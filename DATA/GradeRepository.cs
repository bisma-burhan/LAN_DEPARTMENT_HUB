
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class GradeRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public GradeRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Calculate letter grade using percentage
        private string CalculateGradeLetter(decimal marks, decimal totalMarks)
        {
            decimal percentage = (marks / totalMarks) * 100;

            if (percentage >= 90)
                return "A+";
            else if (percentage >= 80)
                return "A";
            else if (percentage >= 70)
                return "B";
            else if (percentage >= 60)
                return "C";
            else if (percentage >= 50)
                return "D";
            else
                return "F";
        }

        // Get all grades
        public async Task<List<Grade>> GetAllAsync()
        {
            var grades = new List<Grade>();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT GradeId, SubmissionId, MarksObtained,
                       GradeLetter, Feedback, GradedAt
                FROM Grades
                ORDER BY GradeId DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                grades.Add(new Grade
                {
                    GradeId = reader.GetInt32(0),
                    SubmissionId = reader.GetInt32(1),
                    MarksObtained = reader.GetDecimal(2),
                    GradeLetter = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Feedback = reader.IsDBNull(4) ? null : reader.GetString(4),
                    GradedAt = reader.GetDateTime(5)
                });
            }

            return grades;
        }

        // Add a grade
        public async Task<bool> AddAsync(Grade grade)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Grades
                (SubmissionId, MarksObtained, GradeLetter, Feedback)
                VALUES
                (@SubmissionId, @MarksObtained, @GradeLetter, @Feedback)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubmissionId", grade.SubmissionId);
            command.Parameters.AddWithValue("@MarksObtained", grade.MarksObtained);
            command.Parameters.AddWithValue("@GradeLetter",
                (object?)grade.GradeLetter ?? DBNull.Value);
            command.Parameters.AddWithValue("@Feedback",
                (object?)grade.Feedback ?? DBNull.Value);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // Get a submission with its task's total marks and existing grade
        public async Task<Submission?> GetSubmissionForGradingAsync(
            int submissionId, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT S.SubmissionId,
                       S.StudentId,
                       S.AssignmentId,
                       S.LabTaskId,
                       S.SubmissionText,
                       S.FilePath,
                       S.SubmittedAt,
                       S.Status,
                       S.WasLate,
                       ST.StudentName,
                       ST.RollNumber,
                       COALESCE(A.Title, L.Title) AS TaskTitle,
                       CASE
                           WHEN S.AssignmentId IS NOT NULL THEN 'Assignment'
                           ELSE 'Lab Task'
                       END AS TaskType,
                       COALESCE(A.TotalMarks, L.TotalMarks) AS TotalMarks,
                       G.MarksObtained
                FROM Submissions S
                INNER JOIN Students ST
                    ON S.StudentId = ST.StudentId
                LEFT JOIN Assignments A
                    ON S.AssignmentId = A.AssignmentId
                LEFT JOIN LabTasks L
                    ON S.LabTaskId = L.LabTaskId
                INNER JOIN TeacherCourses TC
                    ON TC.TeacherCourseId =
                       COALESCE(A.TeacherCourseId, L.TeacherCourseId)
                LEFT JOIN Grades G
                    ON S.SubmissionId = G.SubmissionId
                WHERE S.SubmissionId = @SubmissionId
                  AND TC.TeacherId = @TeacherId";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubmissionId", submissionId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Submission
                {
                    SubmissionId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    AssignmentId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    LabTaskId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    SubmissionText = reader.IsDBNull(4) ? null : reader.GetString(4),
                    FilePath = reader.IsDBNull(5) ? null : reader.GetString(5),
                    SubmittedAt = reader.GetDateTime(6),
                    Status = reader.GetString(7),
                    WasLate = reader.GetBoolean(8),
                    StudentName = reader.GetString(9),
                    RollNumber = reader.GetString(10),
                    TaskTitle = reader.GetString(11),
                    TaskType = reader.GetString(12),
                    TotalMarks = reader.GetDecimal(13),
                    MarksObtained = reader.IsDBNull(14)
                        ? null : reader.GetDecimal(14)
                };
            }

            return null;
        }

        // Check whether a submission already has a grade
        public async Task<bool> HasGradeAsync(int submissionId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT COUNT(*)
                FROM Grades
                WHERE SubmissionId = @SubmissionId";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SubmissionId", submissionId);

            int count = Convert.ToInt32(await command.ExecuteScalarAsync());

            return count > 0;
        }

        // Save or update a student's grade
        public async Task<bool> SaveGradeAsync(
            int submissionId,
            int teacherId,
            decimal marksObtained,
            string? feedback)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Check teacher ownership and get maximum marks
                string checkQuery = @"
                    SELECT COALESCE(A.TotalMarks, L.TotalMarks)
                    FROM Submissions S
                    LEFT JOIN Assignments A
                        ON S.AssignmentId = A.AssignmentId
                    LEFT JOIN LabTasks L
                        ON S.LabTaskId = L.LabTaskId
                    INNER JOIN TeacherCourses TC
                        ON TC.TeacherCourseId =
                           COALESCE(A.TeacherCourseId, L.TeacherCourseId)
                    WHERE S.SubmissionId = @SubmissionId
                      AND TC.TeacherId = @TeacherId";

                using var checkCommand =
                    new SqlCommand(checkQuery, connection, transaction);

                checkCommand.Parameters.AddWithValue("@SubmissionId", submissionId);
                checkCommand.Parameters.AddWithValue("@TeacherId", teacherId);

                object? result = await checkCommand.ExecuteScalarAsync();

                if (result == null || result == DBNull.Value)
                {
                    transaction.Rollback();
                    return false;
                }

                decimal totalMarks = Convert.ToDecimal(result);

                // Validate marks
                if (totalMarks <= 0 ||
                    marksObtained < 0 ||
                    marksObtained > totalMarks)
                {
                    transaction.Rollback();
                    return false;
                }

                // Calculate letter grade
                string gradeLetter =
                    CalculateGradeLetter(marksObtained, totalMarks);

                // Insert or update grade
                string saveQuery = @"
                    IF EXISTS (
                        SELECT 1
                        FROM Grades
                        WHERE SubmissionId = @SubmissionId
                    )
                    BEGIN
                        UPDATE Grades
                        SET MarksObtained = @MarksObtained,
                            GradeLetter = @GradeLetter,
                            Feedback = @Feedback,
                            GradedAt = GETDATE()
                        WHERE SubmissionId = @SubmissionId
                    END
                    ELSE
                    BEGIN
                        INSERT INTO Grades
                        (SubmissionId, MarksObtained, GradeLetter, Feedback)
                        VALUES
                        (@SubmissionId, @MarksObtained,
                         @GradeLetter, @Feedback)
                    END;

                    UPDATE Submissions
                    SET Status = 'Reviewed'
                    WHERE SubmissionId = @SubmissionId;";

                using var saveCommand =
                    new SqlCommand(saveQuery, connection, transaction);

                saveCommand.Parameters.AddWithValue("@SubmissionId", submissionId);
                saveCommand.Parameters.AddWithValue("@MarksObtained", marksObtained);
                saveCommand.Parameters.AddWithValue("@GradeLetter", gradeLetter);
                saveCommand.Parameters.AddWithValue("@Feedback",
                    (object?)feedback ?? DBNull.Value);

                await saveCommand.ExecuteNonQueryAsync();

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
