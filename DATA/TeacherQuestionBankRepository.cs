
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class TeacherQuestionBankRepository
    {
        private readonly DatabaseConnection _database;

        public TeacherQuestionBankRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // Add a new question to teacher question bank
        public async Task<bool> AddQuestionAsync(
            TeacherQuestionBank question)
        {
            using SqlConnection connection = _database.GetConnection();

            string query = @"
                INSERT INTO TeacherQuestionBank
                (
                    TeacherCourseId,
                    QuestionText,
                    Topic,
                    DifficultyLevel
                )
                VALUES
                (
                    @TeacherCourseId,
                    @QuestionText,
                    @Topic,
                    @DifficultyLevel
                )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TeacherCourseId", question.TeacherCourseId);

            command.Parameters.AddWithValue(
                "@QuestionText", question.QuestionText);

            command.Parameters.AddWithValue(
                "@Topic", (object?)question.Topic ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@DifficultyLevel",
                (object?)question.DifficultyLevel ?? DBNull.Value);

            await connection.OpenAsync();

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // Get questions belonging to a particular teacher
        public async Task<List<TeacherQuestionBank>> GetQuestionsByTeacherAsync(
            int teacherId)
        {
            List<TeacherQuestionBank> questions = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
                SELECT
                    q.QuestionBankId,
                    q.TeacherCourseId,
                    q.QuestionText,
                    q.Topic,
                    q.DifficultyLevel,
                    q.CreatedAt,
                    q.IsActive,
                    c.CourseName
                FROM TeacherQuestionBank q
                INNER JOIN TeacherCourses tc
                    ON q.TeacherCourseId = tc.TeacherCourseId
                INNER JOIN BatchCourses bc
                    ON tc.BatchCourseId = bc.BatchCourseId
                INNER JOIN Courses c
                    ON bc.CourseId = c.CourseId
                WHERE tc.TeacherId = @TeacherId
                  AND q.IsActive = 1
                ORDER BY q.CreatedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherId", teacherId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                questions.Add(new TeacherQuestionBank
                {
                    QuestionBankId = reader.GetInt32(0),
                    TeacherCourseId = reader.GetInt32(1),
                    QuestionText = reader.GetString(2),
                    Topic = reader.IsDBNull(3) ? null : reader.GetString(3),
                    DifficultyLevel = reader.IsDBNull(4)
                        ? null : reader.GetString(4),
                    CreatedAt = reader.GetDateTime(5),
                    IsActive = reader.GetBoolean(6),
                    CourseName = reader.GetString(7)
                });
            }

            return questions;
        }
    }
}
