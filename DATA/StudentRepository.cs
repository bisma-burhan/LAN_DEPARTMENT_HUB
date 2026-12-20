
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class StudentRepository
    {
        private readonly DatabaseConnection _database;

        public StudentRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL STUDENTS
        public async Task<List<Student>> GetAllAsync()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT StudentId, RollNumber, StudentName,
                           Email, Phone, BatchId, SectionId,
                           CurrentSemester, IsActive, CreatedAt
                    FROM Students
                    ORDER BY StudentName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        students.Add(new Student
                        {
                            StudentId = reader.GetInt32(0),
                            RollNumber = reader.GetString(1),
                            StudentName = reader.GetString(2),
                            Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                            BatchId = reader.GetInt32(5),
                            SectionId = reader.GetInt32(6),
                            CurrentSemester = reader.GetInt32(7),
                            IsActive = reader.GetBoolean(8),
                            CreatedAt = reader.GetDateTime(9)
                        });
                    }
                }
            }

            return students;
        }

        // GET STUDENT BY ID
        public async Task<Student?> GetByIdAsync(int studentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT StudentId, RollNumber, StudentName,
                           Email, Phone, BatchId, SectionId,
                           CurrentSemester, IsActive, CreatedAt
                    FROM Students
                    WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Student
                            {
                                StudentId = reader.GetInt32(0),
                                RollNumber = reader.GetString(1),
                                StudentName = reader.GetString(2),
                                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                BatchId = reader.GetInt32(5),
                                SectionId = reader.GetInt32(6),
                                CurrentSemester = reader.GetInt32(7),
                                IsActive = reader.GetBoolean(8),
                                CreatedAt = reader.GetDateTime(9)
                            };
                        }
                    }
                }
            }

            return null;
        }

        // ADD STUDENT
        public async Task<bool> AddAsync(Student student)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Students
                    (RollNumber, StudentName, Email, Phone,
                     BatchId, SectionId, CurrentSemester, IsActive)
                    VALUES
                    (@RollNumber, @StudentName, @Email, @Phone,
                     @BatchId, @SectionId, @CurrentSemester, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RollNumber", student.RollNumber);
                    command.Parameters.AddWithValue("@StudentName", student.StudentName);
                    command.Parameters.AddWithValue("@Email",
                        (object?)student.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone",
                        (object?)student.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@BatchId", student.BatchId);
                    command.Parameters.AddWithValue("@SectionId", student.SectionId);
                    command.Parameters.AddWithValue("@CurrentSemester", student.CurrentSemester);
                    command.Parameters.AddWithValue("@IsActive", student.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // UPDATE STUDENT
        public async Task<bool> UpdateAsync(Student student)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Students
                    SET RollNumber = @RollNumber,
                        StudentName = @StudentName,
                        Email = @Email,
                        Phone = @Phone,
                        BatchId = @BatchId,
                        SectionId = @SectionId,
                        CurrentSemester = @CurrentSemester,
                        IsActive = @IsActive
                    WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", student.StudentId);
                    command.Parameters.AddWithValue("@RollNumber", student.RollNumber);
                    command.Parameters.AddWithValue("@StudentName", student.StudentName);
                    command.Parameters.AddWithValue("@Email",
                        (object?)student.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone",
                        (object?)student.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@BatchId", student.BatchId);
                    command.Parameters.AddWithValue("@SectionId", student.SectionId);
                    command.Parameters.AddWithValue("@CurrentSemester", student.CurrentSemester);
                    command.Parameters.AddWithValue("@IsActive", student.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // DELETE STUDENT
        public async Task<bool> DeleteAsync(int studentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    IF EXISTS (
                        SELECT 1 FROM Enrollments
                        WHERE StudentId = @StudentId
                    )
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        DELETE FROM Students
                        WHERE StudentId = @StudentId;

                        SELECT @@ROWCOUNT;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    int result = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return result > 0;
                }
            }
        }

        // GET ASSIGNMENTS AND LAB TASKS WITH STUDENT SUBMISSION STATUS
        public async Task<List<StudentTask>> GetAvailableTasksAsync(int studentId)
        {
            var tasks = new List<StudentTask>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        A.AssignmentId,
                        CAST(NULL AS INT) AS LabTaskId,
                        A.Title,
                        A.Description,
                        A.AssignedDate,
                        A.DueDate,
                        A.TotalMarks,
                        'Assignment' AS TaskType,
                        COALESCE(SB.Status, 'Not Submitted') AS SubmissionStatus,
                        SB.SubmittedAt,
                        CAST(COALESCE(SB.WasLate, 0) AS BIT) AS WasLate
                    FROM Assignments A
                    INNER JOIN TeacherCourses TC
                        ON A.TeacherCourseId = TC.TeacherCourseId
                    INNER JOIN BatchCourses BC
                        ON TC.BatchCourseId = BC.BatchCourseId
                    INNER JOIN Students S
                        ON BC.BatchId = S.BatchId
                       AND BC.SemesterNumber = S.CurrentSemester
                    LEFT JOIN Submissions SB
                        ON SB.AssignmentId = A.AssignmentId
                       AND SB.StudentId = S.StudentId
                    WHERE S.StudentId = @StudentId
                      AND S.IsActive = 1

                    UNION ALL

                    SELECT
                        CAST(NULL AS INT) AS AssignmentId,
                        L.LabTaskId,
                        L.Title,
                        L.Description,
                        L.AssignedDate,
                        L.DueDate,
                        L.TotalMarks,
                        'Lab Task' AS TaskType,
                        COALESCE(SB.Status, 'Not Submitted') AS SubmissionStatus,
                        SB.SubmittedAt,
                        CAST(COALESCE(SB.WasLate, 0) AS BIT) AS WasLate
                    FROM LabTasks L
                    INNER JOIN TeacherCourses TC
                        ON L.TeacherCourseId = TC.TeacherCourseId
                    INNER JOIN BatchCourses BC
                        ON TC.BatchCourseId = BC.BatchCourseId
                    INNER JOIN Students S
                        ON BC.BatchId = S.BatchId
                       AND BC.SemesterNumber = S.CurrentSemester
                    LEFT JOIN Submissions SB
                        ON SB.LabTaskId = L.LabTaskId
                       AND SB.StudentId = S.StudentId
                    WHERE S.StudentId = @StudentId
                      AND S.IsActive = 1

                    ORDER BY DueDate";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            tasks.Add(new StudentTask
                            {
                                AssignmentId = reader.IsDBNull(0)
                                    ? null : reader.GetInt32(0),

                                LabTaskId = reader.IsDBNull(1)
                                    ? null : reader.GetInt32(1),

                                Title = reader.GetString(2),

                                Description = reader.IsDBNull(3)
                                    ? null : reader.GetString(3),

                                AssignedDate = reader.GetDateTime(4),
                                DueDate = reader.GetDateTime(5),
                                TotalMarks = reader.GetDecimal(6),
                                TaskType = reader.GetString(7),
                                SubmissionStatus = reader.GetString(8),

                                SubmittedAt = reader.IsDBNull(9)
                                    ? null : reader.GetDateTime(9),

                                WasLate = reader.GetBoolean(10)
                            });
                        }
                    }
                }
            }

            return tasks;
        }

        // GET ALL SUBMISSIONS FOR A SPECIFIC STUDENT
        public async Task<List<Submission>> GetSubmissionsByStudentIdAsync(int studentId)
        {
            var submissions = new List<Submission>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        S.SubmissionId,
                        S.StudentId,
                        S.AssignmentId,
                        S.LabTaskId,
                        S.SubmissionText,
                        S.FilePath,
                        S.SubmittedAt,
                        S.Status,
                        S.WasLate,
                        COALESCE(A.Title, L.Title) AS TaskTitle,
                        CASE
                            WHEN S.AssignmentId IS NOT NULL
                            THEN 'Assignment'
                            ELSE 'Lab Task'
                        END AS TaskType,
                        COALESCE(A.TotalMarks, L.TotalMarks) AS TotalMarks,
                        G.MarksObtained
                    FROM Submissions S
                    LEFT JOIN Assignments A
                        ON S.AssignmentId = A.AssignmentId
                    LEFT JOIN LabTasks L
                        ON S.LabTaskId = L.LabTaskId
                    LEFT JOIN Grades G
                        ON S.SubmissionId = G.SubmissionId
                    WHERE S.StudentId = @StudentId
                    ORDER BY S.SubmittedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            submissions.Add(new Submission
                            {
                                SubmissionId = reader.GetInt32(0),
                                StudentId = reader.GetInt32(1),

                                AssignmentId = reader.IsDBNull(2)
                                    ? null : reader.GetInt32(2),

                                LabTaskId = reader.IsDBNull(3)
                                    ? null : reader.GetInt32(3),

                                SubmissionText = reader.IsDBNull(4)
                                    ? null : reader.GetString(4),

                                FilePath = reader.IsDBNull(5)
                                    ? null : reader.GetString(5),

                                SubmittedAt = reader.GetDateTime(6),
                                Status = reader.GetString(7),
                                WasLate = reader.GetBoolean(8),
                                TaskTitle = reader.GetString(9),
                                TaskType = reader.GetString(10),
                                TotalMarks = reader.GetDecimal(11),

                                MarksObtained = reader.IsDBNull(12)
                                    ? null : reader.GetDecimal(12)
                            });
                        }
                    }
                }
            }

            return submissions;
        }

        // GET ALL GRADES FOR A SPECIFIC STUDENT
        public async Task<List<StudentGrade>> GetGradesByStudentIdAsync(int studentId)
        {
            var grades = new List<StudentGrade>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        G.GradeId,
                        G.SubmissionId,
                        COALESCE(A.Title, L.Title) AS TaskTitle,
                        CASE
                            WHEN S.AssignmentId IS NOT NULL
                            THEN 'Assignment'
                            ELSE 'Lab Task'
                        END AS TaskType,
                        COALESCE(A.TotalMarks, L.TotalMarks) AS TotalMarks,
                        G.MarksObtained,
                        G.GradeLetter,
                        G.Feedback,
                        G.GradedAt
                    FROM Grades G
                    INNER JOIN Submissions S
                        ON G.SubmissionId = S.SubmissionId
                    LEFT JOIN Assignments A
                        ON S.AssignmentId = A.AssignmentId
                    LEFT JOIN LabTasks L
                        ON S.LabTaskId = L.LabTaskId
                    WHERE S.StudentId = @StudentId
                    ORDER BY G.GradedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            grades.Add(new StudentGrade
                            {
                                GradeId = reader.GetInt32(0),
                                SubmissionId = reader.GetInt32(1),
                                TaskTitle = reader.GetString(2),
                                TaskType = reader.GetString(3),
                                TotalMarks = reader.GetDecimal(4),
                                MarksObtained = reader.GetDecimal(5),
                                GradeLetter = reader.IsDBNull(6)
                                    ? null : reader.GetString(6),
                                Feedback = reader.IsDBNull(7)
                                    ? null : reader.GetString(7),
                                GradedAt = reader.GetDateTime(8)
                            });
                        }
                    }
                }
            }

            return grades;
        }
    }
}
