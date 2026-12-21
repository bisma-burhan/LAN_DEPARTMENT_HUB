
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class StudentQuizRepository
    {
        private readonly DatabaseConnection _database;

        public StudentQuizRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // Get quizzes available for a student's enrolled courses
        // Future quizzes will also be displayed
        public async Task<List<Quiz>> GetAvailableQuizzesAsync(int studentId)
        {
            var quizzes = new List<Quiz>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT DISTINCT
                        q.QuizId,
                        q.TeacherCourseId,
                        q.QuizTitle,
                        q.Description,
                        q.TotalMarks,
                        q.DurationMinutes,
                        q.StartDate,
                        q.EndDate,
                        q.IsActive,
                        q.CreatedAt
                    FROM Quizzes q
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Students s
                        ON s.BatchId = bc.BatchId
                    INNER JOIN Enrollments e
                        ON e.StudentId = s.StudentId
                       AND e.CourseId = bc.CourseId
                    WHERE s.StudentId = @StudentId
                      AND s.IsActive = 1
                      AND e.Status = 'Enrolled'
                      AND bc.SemesterNumber = s.CurrentSemester
                      AND q.IsActive = 1
                      AND q.EndDate >= GETDATE()
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM QuizAttempts qa
                        WHERE qa.QuizId = q.QuizId
                          AND qa.StudentId = s.StudentId
                          AND qa.IsSubmitted = 1
                    )
                    ORDER BY q.StartDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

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

        // Get one available quiz for a student
        public async Task<Quiz?> GetQuizForStudentAsync(int quizId, int studentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT DISTINCT
                        q.QuizId,
                        q.TeacherCourseId,
                        q.QuizTitle,
                        q.Description,
                        q.TotalMarks,
                        q.DurationMinutes,
                        q.StartDate,
                        q.EndDate,
                        q.IsActive,
                        q.CreatedAt
                    FROM Quizzes q
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Students s
                        ON s.BatchId = bc.BatchId
                    INNER JOIN Enrollments e
                        ON e.StudentId = s.StudentId
                       AND e.CourseId = bc.CourseId
                    WHERE q.QuizId = @QuizId
                      AND s.StudentId = @StudentId
                      AND s.IsActive = 1
                      AND e.Status = 'Enrolled'
                      AND bc.SemesterNumber = s.CurrentSemester
                      AND q.IsActive = 1
                      AND GETDATE() BETWEEN q.StartDate AND q.EndDate
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM QuizAttempts qa
                          WHERE qa.QuizId = q.QuizId
                            AND qa.StudentId = s.StudentId
                            AND qa.IsSubmitted = 1
                      )";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizId", quizId);
                    command.Parameters.AddWithValue("@StudentId", studentId);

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

        // Get quiz questions without revealing correct answers
        public async Task<List<QuizQuestion>> GetStudentQuizQuestionsAsync(
            int quizId, int studentId)
        {
            var questions = new List<QuizQuestion>();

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
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Students s
                        ON s.BatchId = bc.BatchId
                    INNER JOIN Enrollments e
                        ON e.StudentId = s.StudentId
                       AND e.CourseId = bc.CourseId
                    WHERE q.QuizId = @QuizId
                      AND s.StudentId = @StudentId
                      AND s.IsActive = 1
                      AND e.Status = 'Enrolled'
                      AND bc.SemesterNumber = s.CurrentSemester
                    ORDER BY qq.QuestionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizId", quizId);
                    command.Parameters.AddWithValue("@StudentId", studentId);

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

        // Get options without exposing correct answers
        public async Task<List<QuizOption>> GetStudentQuestionOptionsAsync(
            int questionId, int quizId, int studentId)
        {
            var options = new List<QuizOption>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT qo.OptionId, qo.QuestionId, qo.OptionText
                    FROM QuizOptions qo
                    INNER JOIN QuizQuestions qq
                        ON qo.QuestionId = qq.QuestionId
                    INNER JOIN Quizzes q
                        ON qq.QuizId = q.QuizId
                    INNER JOIN TeacherCourses tc
                        ON q.TeacherCourseId = tc.TeacherCourseId
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Students s
                        ON s.BatchId = bc.BatchId
                    INNER JOIN Enrollments e
                        ON e.StudentId = s.StudentId
                       AND e.CourseId = bc.CourseId
                    WHERE qo.QuestionId = @QuestionId
                      AND q.QuizId = @QuizId
                      AND s.StudentId = @StudentId
                      AND s.IsActive = 1
                      AND e.Status = 'Enrolled'
                      AND bc.SemesterNumber = s.CurrentSemester
                    ORDER BY qo.OptionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuestionId", questionId);
                    command.Parameters.AddWithValue("@QuizId", quizId);
                    command.Parameters.AddWithValue("@StudentId", studentId);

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
                                IsCorrect = false
                            });
                        }
                    }
                }
            }

            return options;
        }

        // Start a new quiz attempt or retrieve an existing unsubmitted attempt
        public async Task<QuizAttempt?> StartOrGetAttemptAsync(
            int quizId, int studentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(
                        System.Data.IsolationLevel.Serializable))
                {
                    try
                    {
                        string existingQuery = @"
                            SELECT AttemptId, QuizId, StudentId,
                                   Score, TotalMarks, StartedAt,
                                   SubmittedAt, IsSubmitted
                            FROM QuizAttempts
                            WHERE QuizId = @QuizId
                              AND StudentId = @StudentId";

                        using (SqlCommand command =
                            new SqlCommand(existingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@QuizId", quizId);
                            command.Parameters.AddWithValue("@StudentId", studentId);

                            using (SqlDataReader reader =
                                await command.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    if (reader.GetBoolean(7))
                                        return null;

                                    return new QuizAttempt
                                    {
                                        AttemptId = reader.GetInt32(0),
                                        QuizId = reader.GetInt32(1),
                                        StudentId = reader.GetInt32(2),
                                        Score = reader.GetInt32(3),
                                        TotalMarks = reader.GetInt32(4),
                                        StartedAt = reader.GetDateTime(5),
                                        SubmittedAt = reader.IsDBNull(6)
                                            ? null : reader.GetDateTime(6),
                                        IsSubmitted = reader.GetBoolean(7)
                                    };
                                }
                            }
                        }

                        string eligibilityQuery = @"
                            SELECT q.TotalMarks
                            FROM Quizzes q
                            INNER JOIN TeacherCourses tc
                                ON q.TeacherCourseId = tc.TeacherCourseId
                            INNER JOIN BatchCourses bc
                                ON tc.BatchCourseId = bc.BatchCourseId
                            INNER JOIN Students s
                                ON s.BatchId = bc.BatchId
                            INNER JOIN Enrollments e
                                ON e.StudentId = s.StudentId
                               AND e.CourseId = bc.CourseId
                            WHERE q.QuizId = @QuizId
                              AND s.StudentId = @StudentId
                              AND s.IsActive = 1
                              AND e.Status = 'Enrolled'
                              AND bc.SemesterNumber = s.CurrentSemester
                              AND q.IsActive = 1
                              AND GETDATE() BETWEEN q.StartDate AND q.EndDate";

                        int totalMarks;

                        using (SqlCommand command =
                            new SqlCommand(eligibilityQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@QuizId", quizId);
                            command.Parameters.AddWithValue("@StudentId", studentId);

                            object? result = await command.ExecuteScalarAsync();

                            if (result == null)
                                throw new Exception(
                                    "Quiz is unavailable or you are not eligible.");

                            totalMarks = Convert.ToInt32(result);
                        }

                        string insertQuery = @"
                            INSERT INTO QuizAttempts
                            (QuizId, StudentId, Score, TotalMarks, StartedAt, IsSubmitted)
                            OUTPUT INSERTED.AttemptId, INSERTED.StartedAt
                            VALUES
                            (@QuizId, @StudentId, 0, @TotalMarks, GETDATE(), 0)";

                        QuizAttempt attempt;

                        using (SqlCommand command =
                            new SqlCommand(insertQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@QuizId", quizId);
                            command.Parameters.AddWithValue("@StudentId", studentId);
                            command.Parameters.AddWithValue("@TotalMarks", totalMarks);

                            using (SqlDataReader reader =
                                await command.ExecuteReaderAsync())
                            {
                                await reader.ReadAsync();

                                attempt = new QuizAttempt
                                {
                                    AttemptId = reader.GetInt32(0),
                                    QuizId = quizId,
                                    StudentId = studentId,
                                    Score = 0,
                                    TotalMarks = totalMarks,
                                    StartedAt = reader.GetDateTime(1),
                                    IsSubmitted = false
                                };
                            }
                        }

                        transaction.Commit();

                        return attempt;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Submit quiz and calculate student marks automatically

        public async Task<bool> SubmitQuizAsync(
            int attemptId,
            int studentId,
            Dictionary<int, int> selectedOptions,
            bool isTimeoutSubmission = false)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        string attemptQuery = @"
                    SELECT
                        qa.QuizId,
                        qa.IsSubmitted,
                        qa.StartedAt,
                        q.DurationMinutes,
                        q.EndDate,
                        GETDATE() AS CurrentTime
                    FROM QuizAttempts qa
                    INNER JOIN Quizzes q
                        ON qa.QuizId = q.QuizId
                    WHERE qa.AttemptId = @AttemptId
                      AND qa.StudentId = @StudentId";

                        int quizId;
                        DateTime startedAt;
                        int durationMinutes;
                        DateTime endDate;
                        DateTime currentTime;

                        using (SqlCommand command =
                            new SqlCommand(attemptQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@AttemptId", attemptId);
                            command.Parameters.AddWithValue("@StudentId", studentId);

                            using (SqlDataReader reader =
                                await command.ExecuteReaderAsync())
                            {
                                if (!await reader.ReadAsync())
                                    throw new Exception("Quiz attempt not found.");

                                quizId = reader.GetInt32(0);

                                if (reader.GetBoolean(1))
                                    return false;

                                startedAt = reader.GetDateTime(2);
                                durationMinutes = reader.GetInt32(3);
                                endDate = reader.GetDateTime(4);
                                currentTime = reader.GetDateTime(5);
                            }
                        }

                        // Check actual quiz expiry using server time
                        DateTime timeLimit =
                            startedAt.AddMinutes(durationMinutes);

                        bool hasExpired =
                            currentTime >= timeLimit ||
                            currentTime >= endDate;

                        // Normal submission only before expiry.
                        // Timeout submission only after actual expiry.
                        if (hasExpired != isTimeoutSubmission)
                            return false;

                        // Get all quiz questions
                        string questionsQuery = @"
                    SELECT QuestionId, Marks
                    FROM QuizQuestions
                    WHERE QuizId = @QuizId";

                        var questions =
                            new List<(int QuestionId, int Marks)>();

                        using (SqlCommand command =
                            new SqlCommand(questionsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@QuizId", quizId);

                            using (SqlDataReader reader =
                                await command.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    questions.Add((
                                        reader.GetInt32(0),
                                        reader.GetInt32(1)
                                    ));
                                }
                            }
                        }

                        int totalScore = 0;

                        // Evaluate and save answers
                        foreach (var question in questions)
                        {
                            int? selectedOptionId = null;
                            bool isCorrect = false;
                            int marksObtained = 0;

                            if (selectedOptions.TryGetValue(
                                question.QuestionId, out int optionId))
                            {
                                string checkOptionQuery = @"
                            SELECT IsCorrect
                            FROM QuizOptions
                            WHERE OptionId = @OptionId
                              AND QuestionId = @QuestionId";

                                using (SqlCommand command =
                                    new SqlCommand(
                                        checkOptionQuery,
                                        connection,
                                        transaction))
                                {
                                    command.Parameters.AddWithValue(
                                        "@OptionId", optionId);

                                    command.Parameters.AddWithValue(
                                        "@QuestionId", question.QuestionId);

                                    object? result =
                                        await command.ExecuteScalarAsync();

                                    if (result == null)
                                        throw new Exception(
                                            "Invalid quiz option selected.");

                                    isCorrect = Convert.ToBoolean(result);
                                    selectedOptionId = optionId;
                                }
                            }

                            if (isCorrect)
                            {
                                marksObtained = question.Marks;
                                totalScore += marksObtained;
                            }

                            string insertAnswerQuery = @"
                        INSERT INTO QuizAttemptAnswers
                        (
                            AttemptId,
                            QuestionId,
                            SelectedOptionId,
                            IsCorrect,
                            MarksObtained
                        )
                        VALUES
                        (
                            @AttemptId,
                            @QuestionId,
                            @SelectedOptionId,
                            @IsCorrect,
                            @MarksObtained
                        )";

                            using (SqlCommand command =
                                new SqlCommand(
                                    insertAnswerQuery,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.AddWithValue(
                                    "@AttemptId", attemptId);

                                command.Parameters.AddWithValue(
                                    "@QuestionId", question.QuestionId);

                                command.Parameters.AddWithValue(
                                    "@SelectedOptionId",
                                    (object?)selectedOptionId ?? DBNull.Value);

                                command.Parameters.AddWithValue(
                                    "@IsCorrect", isCorrect);

                                command.Parameters.AddWithValue(
                                    "@MarksObtained", marksObtained);

                                await command.ExecuteNonQueryAsync();
                            }
                        }

                        // Update final quiz attempt
                        string updateQuery = @"
                    UPDATE QuizAttempts
                    SET Score = @Score,
                        SubmittedAt = GETDATE(),
                        IsSubmitted = 1
                    WHERE AttemptId = @AttemptId
                      AND StudentId = @StudentId
                      AND IsSubmitted = 0";

                        using (SqlCommand command =
                            new SqlCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@Score", totalScore);

                            command.Parameters.AddWithValue(
                                "@AttemptId", attemptId);

                            command.Parameters.AddWithValue(
                                "@StudentId", studentId);

                            int rows = await command.ExecuteNonQueryAsync();

                            if (rows != 1)
                                throw new Exception(
                                    "Quiz submission could not be completed.");
                        }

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



        // Get all submitted quiz results for a student
        public async Task<List<StudentQuizResult>> GetStudentQuizResultsAsync(int studentId)
        {
            var results = new List<StudentQuizResult>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        qa.AttemptId,
                        q.QuizId,
                        q.QuizTitle,
                        qa.Score,
                        qa.TotalMarks,
                        qa.StartedAt,
                        qa.SubmittedAt,
                        COUNT(DISTINCT qq.QuestionId) AS TotalQuestions
                    FROM QuizAttempts qa
                    INNER JOIN Quizzes q
                        ON qa.QuizId = q.QuizId
                    LEFT JOIN QuizQuestions qq
                        ON qq.QuizId = q.QuizId
                    WHERE qa.StudentId = @StudentId
                      AND qa.IsSubmitted = 1
                    GROUP BY
                        qa.AttemptId,
                        q.QuizId,
                        q.QuizTitle,
                        qa.Score,
                        qa.TotalMarks,
                        qa.StartedAt,
                        qa.SubmittedAt
                    ORDER BY qa.SubmittedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int score = reader.GetInt32(3);
                            int totalMarks = reader.GetInt32(4);

                            results.Add(new StudentQuizResult
                            {
                                AttemptId = reader.GetInt32(0),
                                QuizId = reader.GetInt32(1),
                                QuizTitle = reader.GetString(2),
                                Score = score,
                                TotalMarks = totalMarks,
                                StartedAt = reader.GetDateTime(5),

                                SubmittedAt = reader.IsDBNull(6)
                                    ? null
                                    : reader.GetDateTime(6),

                                Percentage = totalMarks > 0
                                    ? Math.Round((decimal)score / totalMarks * 100, 2)
                                    : 0,

                                TotalQuestions = reader.GetInt32(7)
                            });
                        }
                    }
                }
            }

            return results;
        }



        // Get question-wise review for a submitted quiz
        public async Task<(string QuizTitle, List<LAN_Department_Hub.Pages.QuizReviewQuestion> Questions)?>
            GetQuizReviewAsync(int attemptId, int studentId)
        {
            var questions = new List<LAN_Department_Hub.Pages.QuizReviewQuestion>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        q.QuizTitle,
                        qq.QuestionId,
                        qq.QuestionText,
                        qq.Marks,
                        selected.OptionText AS SelectedAnswer,
                        correct.OptionText AS CorrectAnswer,
                        ISNULL(qa.IsCorrect, 0) AS IsCorrect,
                        ISNULL(qa.MarksObtained, 0) AS MarksObtained
                    FROM QuizAttempts attempt
                    INNER JOIN Quizzes q
                        ON q.QuizId = attempt.QuizId
                    INNER JOIN QuizQuestions qq
                        ON qq.QuizId = q.QuizId
                    LEFT JOIN QuizAttemptAnswers qa
                        ON qa.AttemptId = attempt.AttemptId
                       AND qa.QuestionId = qq.QuestionId
                    LEFT JOIN QuizOptions selected
                        ON selected.OptionId = qa.SelectedOptionId
                    LEFT JOIN QuizOptions correct
                        ON correct.QuestionId = qq.QuestionId
                       AND correct.IsCorrect = 1
                    WHERE attempt.AttemptId = @AttemptId
                      AND attempt.StudentId = @StudentId
                      AND attempt.IsSubmitted = 1
                    ORDER BY qq.QuestionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AttemptId", attemptId);
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        string quizTitle = string.Empty;

                        while (await reader.ReadAsync())
                        {
                            quizTitle = reader.GetString(0);

                            questions.Add(new LAN_Department_Hub.Pages.QuizReviewQuestion
                            {
                                QuestionId = reader.GetInt32(1),
                                QuestionText = reader.GetString(2),
                                Marks = reader.GetInt32(3),

                                SelectedAnswer = reader.IsDBNull(4)
                                    ? "Not Answered"
                                    : reader.GetString(4),

                                CorrectAnswer = reader.IsDBNull(5)
                                    ? "Not Available"
                                    : reader.GetString(5),

                                IsCorrect = reader.GetBoolean(6),
                                MarksObtained = reader.GetInt32(7)
                            });
                        }

                        if (questions.Count == 0)
                            return null;

                        return (quizTitle, questions);
                    }
                }
            }
        }


    }
}
