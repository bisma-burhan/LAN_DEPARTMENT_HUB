
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class SubmissionRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public SubmissionRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Get all submissions
        public async Task<List<Submission>> GetAllAsync()
        {
            var submissions = new List<Submission>();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT SubmissionId, StudentId, AssignmentId,
                       LabTaskId, SubmissionText, FilePath,
                       SubmittedAt, Status, WasLate
                FROM Submissions
                ORDER BY SubmissionId DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                submissions.Add(new Submission
                {
                    SubmissionId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    AssignmentId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    LabTaskId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    SubmissionText = reader.IsDBNull(4) ? null : reader.GetString(4),
                    FilePath = reader.IsDBNull(5) ? null : reader.GetString(5),
                    SubmittedAt = reader.GetDateTime(6),
                    Status = reader.GetString(7),
                    WasLate = reader.GetBoolean(8)
                });
            }

            return submissions;
        }

        // Add submission, detect late work and prevent duplicates
        public async Task<bool> AddAsync(Submission submission)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            // Validate that exactly one task ID is provided
            if (submission.AssignmentId.HasValue ==
                submission.LabTaskId.HasValue)
            {
                return false;
            }

            // Check whether student already submitted this task
            string duplicateQuery;

            if (submission.AssignmentId.HasValue)
            {
                duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM Submissions
                    WHERE StudentId = @StudentId
                    AND AssignmentId = @TaskId";
            }
            else
            {
                duplicateQuery = @"
                    SELECT COUNT(*)
                    FROM Submissions
                    WHERE StudentId = @StudentId
                    AND LabTaskId = @TaskId";
            }

            using var duplicateCommand =
                new SqlCommand(duplicateQuery, connection);

            duplicateCommand.Parameters.AddWithValue(
                "@StudentId", submission.StudentId);

            int taskId = submission.AssignmentId
                ?? submission.LabTaskId!.Value;

            duplicateCommand.Parameters.AddWithValue("@TaskId", taskId);

            int existingSubmission = Convert.ToInt32(
                await duplicateCommand.ExecuteScalarAsync());

            if (existingSubmission > 0)
            {
                return false;
            }

            // Get task deadline
            string deadlineQuery;

            if (submission.AssignmentId.HasValue)
            {
                deadlineQuery = @"
                    SELECT DueDate
                    FROM Assignments
                    WHERE AssignmentId = @TaskId";
            }
            else
            {
                deadlineQuery = @"
                    SELECT DueDate
                    FROM LabTasks
                    WHERE LabTaskId = @TaskId";
            }

            using var deadlineCommand =
                new SqlCommand(deadlineQuery, connection);

            deadlineCommand.Parameters.AddWithValue("@TaskId", taskId);

            object? result = await deadlineCommand.ExecuteScalarAsync();

            if (result == null || result == DBNull.Value)
            {
                return false;
            }

            DateTime dueDate = Convert.ToDateTime(result);

            // Calculate late status
            string status = DateTime.Now.Date > dueDate.Date
                ? "Late"
                : "Submitted";

            submission.WasLate = status == "Late";

            // Insert submission
            string query = @"
                INSERT INTO Submissions
                (StudentId, AssignmentId, LabTaskId,
                 SubmissionText, FilePath, Status, WasLate)
                VALUES
                (@StudentId, @AssignmentId, @LabTaskId,
                 @SubmissionText, @FilePath, @Status, @WasLate)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@StudentId", submission.StudentId);

            command.Parameters.AddWithValue(
                "@AssignmentId",
                (object?)submission.AssignmentId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@LabTaskId",
                (object?)submission.LabTaskId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@SubmissionText",
                (object?)submission.SubmissionText ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@FilePath",
                (object?)submission.FilePath ?? DBNull.Value);

            command.Parameters.AddWithValue("@Status", status);

            command.Parameters.AddWithValue(
                "@WasLate", submission.WasLate);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // Get submissions for courses assigned to a specific teacher
        public async Task<List<Submission>> GetByTeacherIdAsync(int teacherId)
        {
            var submissions = new List<Submission>();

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
                       END AS TaskType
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
                WHERE TC.TeacherId = @TeacherId
                ORDER BY S.SubmittedAt DESC";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                submissions.Add(new Submission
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
                    TaskType = reader.GetString(12)
                });
            }

            return submissions;
        }
    }
}
