
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.Pages;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class QuizRepository
    {
        private readonly DatabaseConnection _database;

        public QuizRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // 1. Get all quizzes created by one teacher
        public async Task<List<Quiz>> GetQuizzesByTeacherIdAsync(int teacherId)
        {
            var quizzes = new List<Quiz>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT q.QuizId, q.TeacherCourseId,
                           q.QuizTitle, q.Description,
                           q.TotalMarks, q.DurationMinutes,
                           q.StartDate, q.EndDate,
                           q.IsActive, q.CreatedAt
                    FROM Quizzes q
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE tc.TeacherId = @TeacherId
                    ORDER BY q.QuizId DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            quizzes.Add(new Quiz
                            {
                                QuizId = reader.GetInt32(0),
                                TeacherCourseId = reader.GetInt32(1),
                                QuizTitle = reader.GetString(2),
                                Description = reader.IsDBNull(3)
                                    ? null : reader.GetString(3),
                                TotalMarks = reader.GetInt32(4),
                                DurationMinutes = reader.GetInt32(5),
                                StartDate = reader.GetDateTime(6),
                                EndDate = reader.GetDateTime(7),
                                IsActive = reader.GetBoolean(8),
                                CreatedAt = reader.IsDBNull(9)
                                    ? DateTime.MinValue
                                    : reader.GetDateTime(9)
                            });
                        }
                    }
                }
            }

            return quizzes;
        }

        // 2. Get one quiz belonging to a teacher
        public async Task<Quiz?> GetQuizByIdAsync(
            int quizId, int teacherId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT q.QuizId, q.TeacherCourseId,
                           q.QuizTitle, q.Description,
                           q.TotalMarks, q.DurationMinutes,
                           q.StartDate, q.EndDate,
                           q.IsActive, q.CreatedAt
                    FROM Quizzes q
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE q.QuizId = @QuizId
                      AND tc.TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizId", quizId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Quiz
                            {
                                QuizId = reader.GetInt32(0),
                                TeacherCourseId = reader.GetInt32(1),
                                QuizTitle = reader.GetString(2),
                                Description = reader.IsDBNull(3)
                                    ? null : reader.GetString(3),
                                TotalMarks = reader.GetInt32(4),
                                DurationMinutes = reader.GetInt32(5),
                                StartDate = reader.GetDateTime(6),
                                EndDate = reader.GetDateTime(7),
                                IsActive = reader.GetBoolean(8),
                                CreatedAt = reader.IsDBNull(9)
                                    ? DateTime.MinValue
                                    : reader.GetDateTime(9)
                            };
                        }
                    }
                }
            }

            return null;
        }

        // 3. Create a quiz for a teacher's assigned course
        public async Task<int> CreateQuizAsync(
            Quiz quiz, int teacherId)
        {
            if (quiz.TotalMarks <= 0 || quiz.DurationMinutes <= 0)
                throw new ArgumentException(
                    "Total marks and duration must be greater than zero.");

            if (quiz.EndDate <= quiz.StartDate)
                throw new ArgumentException(
                    "Quiz end date must be later than start date.");

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Quizzes
                    (
                        TeacherCourseId, QuizTitle, Description,
                        TotalMarks, DurationMinutes,
                        StartDate, EndDate, IsActive
                    )
                    OUTPUT INSERTED.QuizId
                    SELECT
                        TeacherCourseId, @QuizTitle, @Description,
                        @TotalMarks, @DurationMinutes,
                        @StartDate, @EndDate, @IsActive
                    FROM TeacherCourses
                    WHERE TeacherCourseId = @TeacherCourseId
                      AND TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@TeacherCourseId", quiz.TeacherCourseId);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    command.Parameters.AddWithValue(
                        "@QuizTitle", quiz.QuizTitle);

                    command.Parameters.AddWithValue(
                        "@Description",
                        (object?)quiz.Description ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@TotalMarks", quiz.TotalMarks);

                    command.Parameters.AddWithValue(
                        "@DurationMinutes", quiz.DurationMinutes);

                    command.Parameters.AddWithValue(
                        "@StartDate", quiz.StartDate);

                    command.Parameters.AddWithValue(
                        "@EndDate", quiz.EndDate);

                    command.Parameters.AddWithValue(
                        "@IsActive", quiz.IsActive);

                    object? result = await command.ExecuteScalarAsync();

                    if (result == null)
                        throw new Exception(
                            "Invalid teacher course assignment.");

                    return Convert.ToInt32(result);
                }
            }
        }

        // 4. Add a question to a teacher's quiz
        public async Task<int> AddQuestionAsync(
            QuizQuestion question, int teacherId)
        {
            if (question.Marks <= 0)
                throw new ArgumentException(
                    "Question marks must be greater than zero.");

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO QuizQuestions
                    (QuizId, QuestionText, Marks)
                    OUTPUT INSERTED.QuestionId
                    SELECT q.QuizId, @QuestionText, @Marks
                    FROM Quizzes q
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE q.QuizId = @QuizId
                      AND tc.TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@QuizId", question.QuizId);

                    command.Parameters.AddWithValue(
                        "@QuestionText", question.QuestionText);

                    command.Parameters.AddWithValue(
                        "@Marks", question.Marks);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    object? result = await command.ExecuteScalarAsync();

                    if (result == null)
                        throw new Exception(
                            "Quiz not found or teacher is not authorized.");

                    return Convert.ToInt32(result);
                }
            }
        }

        // 5. Get all questions of a teacher's quiz
        public async Task<List<QuizQuestion>> GetQuestionsByQuizIdAsync(
            int quizId, int teacherId)
        {
            var questions = new List<QuizQuestion>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT qq.QuestionId, qq.QuizId,
                           qq.QuestionText, qq.Marks
                    FROM QuizQuestions qq
                    INNER JOIN Quizzes q ON qq.QuizId = q.QuizId
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE qq.QuizId = @QuizId
                      AND tc.TeacherId = @TeacherId
                    ORDER BY qq.QuestionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizId", quizId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            questions.Add(new QuizQuestion
                            {
                                QuestionId = reader.GetInt32(0),
                                QuizId = reader.GetInt32(1),
                                QuestionText = reader.GetString(2),
                                Marks = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            return questions;
        }

        // 6. Add an option to a teacher's question
        public async Task<int> AddOptionAsync(
            QuizOption option, int teacherId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO QuizOptions
                    (QuestionId, OptionText, IsCorrect)
                    OUTPUT INSERTED.OptionId
                    SELECT qq.QuestionId, @OptionText, @IsCorrect
                    FROM QuizQuestions qq
                    INNER JOIN Quizzes q ON qq.QuizId = q.QuizId
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE qq.QuestionId = @QuestionId
                      AND tc.TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@QuestionId", option.QuestionId);

                    command.Parameters.AddWithValue(
                        "@OptionText", option.OptionText);

                    command.Parameters.AddWithValue(
                        "@IsCorrect", option.IsCorrect);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    object? result = await command.ExecuteScalarAsync();

                    if (result == null)
                        throw new Exception(
                            "Question not found or teacher is not authorized.");

                    return Convert.ToInt32(result);
                }
            }
        }

        // 7. Get options of a teacher's question
        public async Task<List<QuizOption>> GetOptionsByQuestionIdAsync(
            int questionId, int teacherId)
        {
            var options = new List<QuizOption>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT qo.OptionId, qo.QuestionId,
                           qo.OptionText, qo.IsCorrect
                    FROM QuizOptions qo
                    INNER JOIN QuizQuestions qq
                        ON qo.QuestionId = qq.QuestionId
                    INNER JOIN Quizzes q
                        ON qq.QuizId = q.QuizId
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE qo.QuestionId = @QuestionId
                      AND tc.TeacherId = @TeacherId
                    ORDER BY qo.OptionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@QuestionId", questionId);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            options.Add(new QuizOption
                            {
                                OptionId = reader.GetInt32(0),
                                QuestionId = reader.GetInt32(1),
                                OptionText = reader.GetString(2),
                                IsCorrect = reader.GetBoolean(3)
                            });
                        }
                    }
                }
            }

            return options;
        }



        // 8. Add a question with four options in one transaction
        public async Task<int> AddQuestionWithOptionsAsync(
            QuizQuestion question,
            List<QuizOption> options,
            int teacherId)
        {
            if (string.IsNullOrWhiteSpace(question.QuestionText))
                throw new ArgumentException("Question text is required.");

            if (question.Marks <= 0)
                throw new ArgumentException("Question marks must be greater than zero.");

            if (options == null || options.Count != 4)
                throw new ArgumentException("Exactly four options are required.");

            if (options.Any(o => string.IsNullOrWhiteSpace(o.OptionText)))
                throw new ArgumentException("All four options must have text.");

            if (options.Count(o => o.IsCorrect) != 1)
                throw new ArgumentException("Exactly one option must be correct.");

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                using (SqlTransaction transaction =
                       (SqlTransaction)await connection.BeginTransactionAsync())
                {
                    try
                    {
                        // Check quiz ownership and remaining marks
                        string checkQuery = @"
                    SELECT q.TotalMarks,
                           ISNULL(SUM(qq.Marks), 0) AS UsedMarks
                    FROM Quizzes q
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    LEFT JOIN QuizQuestions qq
                        ON q.QuizId = qq.QuizId
                    WHERE q.QuizId = @QuizId
                      AND tc.TeacherId = @TeacherId
                    GROUP BY q.TotalMarks";

                        int totalMarks;
                        int usedMarks;

                        using (SqlCommand checkCommand =
                               new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue(
                                "@QuizId", question.QuizId);

                            checkCommand.Parameters.AddWithValue(
                                "@TeacherId", teacherId);

                            using (SqlDataReader reader =
                                   await checkCommand.ExecuteReaderAsync())
                            {
                                if (!await reader.ReadAsync())
                                    throw new Exception(
                                        "Quiz not found or you are not authorized.");

                                totalMarks = reader.GetInt32(0);
                                usedMarks = reader.GetInt32(1);
                            }
                        }

                        if (usedMarks + question.Marks > totalMarks)
                            throw new Exception(
                                "Question marks exceed the quiz total marks.");

                        // Insert question
                        string questionQuery = @"
                    INSERT INTO QuizQuestions
                    (QuizId, QuestionText, Marks)
                    OUTPUT INSERTED.QuestionId
                    VALUES (@QuizId, @QuestionText, @Marks)";

                        int questionId;

                        using (SqlCommand questionCommand =
                               new SqlCommand(questionQuery, connection, transaction))
                        {
                            questionCommand.Parameters.AddWithValue(
                                "@QuizId", question.QuizId);

                            questionCommand.Parameters.AddWithValue(
                                "@QuestionText", question.QuestionText);

                            questionCommand.Parameters.AddWithValue(
                                "@Marks", question.Marks);

                            questionId = Convert.ToInt32(
                                await questionCommand.ExecuteScalarAsync());
                        }

                        // Insert all four options
                        string optionQuery = @"
                    INSERT INTO QuizOptions
                    (QuestionId, OptionText, IsCorrect)
                    VALUES (@QuestionId, @OptionText, @IsCorrect)";

                        foreach (var option in options)
                        {
                            using (SqlCommand optionCommand =
                                   new SqlCommand(optionQuery, connection, transaction))
                            {
                                optionCommand.Parameters.AddWithValue(
                                    "@QuestionId", questionId);

                                optionCommand.Parameters.AddWithValue(
                                    "@OptionText", option.OptionText);

                                optionCommand.Parameters.AddWithValue(
                                    "@IsCorrect", option.IsCorrect);

                                await optionCommand.ExecuteNonQueryAsync();
                            }
                        }

                        await transaction.CommitAsync();

                        return questionId;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }





        // 9. Get one question belonging to a teacher
        public async Task<QuizQuestion?> GetQuestionByIdAsync(
            int questionId, int teacherId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT qq.QuestionId, qq.QuizId,
                   qq.QuestionText, qq.Marks
            FROM QuizQuestions qq
            INNER JOIN Quizzes q
                ON qq.QuizId = q.QuizId
            INNER JOIN TeacherCourses tc
                ON q.TeacherCourseId = tc.TeacherCourseId
            WHERE qq.QuestionId = @QuestionId
              AND tc.TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuestionId", questionId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new QuizQuestion
                            {
                                QuestionId = reader.GetInt32(0),
                                QuizId = reader.GetInt32(1),
                                QuestionText = reader.GetString(2),
                                Marks = reader.GetInt32(3)
                            };
                        }
                    }
                }
            }

            return null;
        }

        // Add exactly four options to an existing question
        public async Task AddOptionsForExistingQuestionAsync(
            int questionId,
            List<QuizOption> options,
            int teacherId)
        {
            if (options.Count != 4)
                throw new Exception("Exactly four options are required.");

            if (options.Any(o => string.IsNullOrWhiteSpace(o.OptionText)))
                throw new Exception("All four options must have text.");

            if (options.Count(o => o.IsCorrect) != 1)
                throw new Exception("Select exactly one correct option.");

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM QuizQuestions qq
                    INNER JOIN Quizzes q ON qq.QuizId = q.QuizId
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    WHERE qq.QuestionId = @QuestionId
                      AND tc.TeacherId = @TeacherId
                      AND NOT EXISTS (
                          SELECT 1 FROM QuizOptions
                          WHERE QuestionId = qq.QuestionId
                      )";

                        using (SqlCommand checkCommand =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@QuestionId", questionId);
                            checkCommand.Parameters.AddWithValue("@TeacherId", teacherId);

                            int allowed = (int)await checkCommand.ExecuteScalarAsync();

                            if (allowed == 0)
                                throw new Exception(
                                    "Question not found, access denied, or options already exist.");
                        }

                        foreach (var option in options)
                        {
                            string insertQuery = @"
                        INSERT INTO QuizOptions
                        (QuestionId, OptionText, IsCorrect)
                        VALUES
                        (@QuestionId, @OptionText, @IsCorrect)";

                            using (SqlCommand command =
                                new SqlCommand(insertQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@QuestionId", questionId);
                                command.Parameters.AddWithValue("@OptionText", option.OptionText);
                                command.Parameters.AddWithValue("@IsCorrect", option.IsCorrect);

                                await command.ExecuteNonQueryAsync();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<List<StudentQuizResult>> GetTeacherQuizResultsAsync(int teacherId)
        {
            var results = new List<StudentQuizResult>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT
                qa.AttemptId,
                qa.QuizId,
                q.QuizTitle,
                s.StudentId,
                s.StudentName,
                s.RollNumber,
                qa.Score,
                qa.TotalMarks,
                qa.StartedAt,
                qa.SubmittedAt,
                COUNT(DISTINCT qquestion.QuestionId) AS TotalQuestions
            FROM QuizAttempts qa
            INNER JOIN Quizzes q
                ON qa.QuizId = q.QuizId
            INNER JOIN TeacherCourses tc
                ON q.TeacherCourseId = tc.TeacherCourseId
            INNER JOIN Students s
                ON qa.StudentId = s.StudentId
            LEFT JOIN QuizQuestions qquestion
                ON q.QuizId = qquestion.QuizId
            WHERE tc.TeacherId = @TeacherId
              AND qa.IsSubmitted = 1
            GROUP BY
                qa.AttemptId,
                qa.QuizId,
                q.QuizTitle,
                s.StudentId,
                s.StudentName,
                s.RollNumber,
                qa.Score,
                qa.TotalMarks,
                qa.StartedAt,
                qa.SubmittedAt
            ORDER BY qa.SubmittedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int score = reader.GetInt32(6);
                            int totalMarks = reader.GetInt32(7);

                            results.Add(new StudentQuizResult
                            {
                                AttemptId = reader.GetInt32(0),
                                QuizId = reader.GetInt32(1),
                                QuizTitle = reader.GetString(2),
                                StudentId = reader.GetInt32(3),
                                StudentName = reader.GetString(4),
                                RollNumber = reader.GetString(5),
                                Score = score,
                                TotalMarks = totalMarks,
                                StartedAt = reader.GetDateTime(8),
                                SubmittedAt = reader.IsDBNull(9)
                                    ? null
                                    : reader.GetDateTime(9),
                                Percentage = totalMarks > 0
                                    ? Math.Round((decimal)score / totalMarks * 100, 2)
                                    : 0,
                                TotalQuestions = reader.GetInt32(10)
                            });
                        }
                    }
                }
            }

            return results;
        }


        public async Task<(string QuizTitle, List<QuizReviewQuestion> Questions)?>
            GetTeacherQuizReviewAsync(int attemptId, int teacherId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT
                q.QuizTitle,
                qq.QuestionId,
                qq.QuestionText,
                qq.Marks,
                selectedOption.OptionText AS SelectedAnswer,
                correctOption.OptionText AS CorrectAnswer,
                qaa.IsCorrect,
                qaa.MarksObtained
            FROM QuizAttempts qa
            INNER JOIN Quizzes q
                ON qa.QuizId = q.QuizId
            INNER JOIN TeacherCourses tc
                ON q.TeacherCourseId = tc.TeacherCourseId
            INNER JOIN QuizAttemptAnswers qaa
                ON qa.AttemptId = qaa.AttemptId
            INNER JOIN QuizQuestions qq
                ON qaa.QuestionId = qq.QuestionId
            LEFT JOIN QuizOptions selectedOption
                ON qaa.SelectedOptionId = selectedOption.OptionId
            LEFT JOIN QuizOptions correctOption
                ON correctOption.QuestionId = qq.QuestionId
                AND correctOption.IsCorrect = 1
            WHERE qa.AttemptId = @AttemptId
              AND tc.TeacherId = @TeacherId
              AND qa.IsSubmitted = 1
            ORDER BY qq.QuestionId";

                string quizTitle = "";
                var questions = new List<QuizReviewQuestion>();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AttemptId", attemptId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            quizTitle = reader.GetString(0);

                            questions.Add(new QuizReviewQuestion
                            {
                                QuestionId = reader.GetInt32(1),
                                QuestionText = reader.GetString(2),
                                Marks = reader.GetInt32(3),

                                SelectedAnswer = reader.IsDBNull(4)
                                    ? "Not Answered"
                                    : reader.GetString(4),

                                CorrectAnswer = reader.IsDBNull(5)
                                    ? ""
                                    : reader.GetString(5),

                                IsCorrect = reader.GetBoolean(6),
                                MarksObtained = reader.GetInt32(7)
                            });
                        }
                    }
                }

                if (questions.Count == 0)
                    return null;

                return (quizTitle, questions);
            }
        }


        public async Task<List<StudentQuizResult>> GetAllQuizResultsAsync()
        {
            var results = new List<StudentQuizResult>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT
                qa.AttemptId,
                qa.QuizId,
                q.QuizTitle,
                s.StudentId,
                s.StudentName,
                s.RollNumber,
                qa.Score,
                qa.TotalMarks,
                qa.StartedAt,
                qa.SubmittedAt,
                COUNT(DISTINCT qq.QuestionId) AS TotalQuestions
            FROM QuizAttempts qa
            INNER JOIN Quizzes q
                ON qa.QuizId = q.QuizId
            INNER JOIN Students s
                ON qa.StudentId = s.StudentId
            LEFT JOIN QuizQuestions qq
                ON q.QuizId = qq.QuizId
            WHERE qa.IsSubmitted = 1
            GROUP BY
                qa.AttemptId,
                qa.QuizId,
                q.QuizTitle,
                s.StudentId,
                s.StudentName,
                s.RollNumber,
                qa.Score,
                qa.TotalMarks,
                qa.StartedAt,
                qa.SubmittedAt
            ORDER BY qa.SubmittedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int score = reader.GetInt32(6);
                            int totalMarks = reader.GetInt32(7);

                            results.Add(new StudentQuizResult
                            {
                                AttemptId = reader.GetInt32(0),
                                QuizId = reader.GetInt32(1),
                                QuizTitle = reader.GetString(2),
                                StudentId = reader.GetInt32(3),
                                StudentName = reader.GetString(4),
                                RollNumber = reader.GetString(5),
                                Score = score,
                                TotalMarks = totalMarks,
                                StartedAt = reader.GetDateTime(8),
                                SubmittedAt = reader.IsDBNull(9)
                                    ? null
                                    : reader.GetDateTime(9),
                                Percentage = totalMarks > 0
                                    ? Math.Round(
                                        (decimal)score / totalMarks * 100, 2)
                                    : 0,
                                TotalQuestions = reader.GetInt32(10)
                            });
                        }
                    }
                }
            }

            return results;
        }




    }
}
