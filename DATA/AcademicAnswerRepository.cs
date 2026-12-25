
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class AcademicAnswerRepository
    {
        private readonly DatabaseConnection _database;

        public AcademicAnswerRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // Add answer to an academic question
        public async Task<bool> AddAnswerAsync(AcademicAnswer answer)
        {
            using SqlConnection connection = _database.GetConnection();

            string query = @"
                INSERT INTO AcademicAnswers
                (
                    AcademicQuestionId,
                    UserId,
                    UserRole,
                    AnswerText
                )
                VALUES
                (
                    @AcademicQuestionId,
                    @UserId,
                    @UserRole,
                    @AnswerText
                )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AcademicQuestionId", answer.AcademicQuestionId);

            command.Parameters.AddWithValue(
                "@UserId", answer.UserId);

            command.Parameters.AddWithValue(
                "@UserRole", answer.UserRole);

            command.Parameters.AddWithValue(
                "@AnswerText", answer.AnswerText);

            await connection.OpenAsync();

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // Get answers for a particular question
        public async Task<List<AcademicAnswer>> GetAnswersByQuestionAsync(
            int academicQuestionId)
        {
            List<AcademicAnswer> answers = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
                SELECT
                    AcademicAnswerId,
                    AcademicQuestionId,
                    UserId,
                    UserRole,
                    AnswerText,
                    AnsweredAt,
                    IsActive
                FROM AcademicAnswers
                WHERE AcademicQuestionId = @AcademicQuestionId
                  AND IsActive = 1
                ORDER BY AnsweredAt ASC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AcademicQuestionId", academicQuestionId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                answers.Add(new AcademicAnswer
                {
                    AcademicAnswerId = reader.GetInt32(0),
                    AcademicQuestionId = reader.GetInt32(1),
                    UserId = reader.GetInt32(2),
                    UserRole = reader.GetString(3),
                    AnswerText = reader.GetString(4),
                    AnsweredAt = reader.GetDateTime(5),
                    IsActive = reader.GetBoolean(6)
                });
            }

            return answers;
        }

        // Get answers with Student or Teacher names
        public async Task<List<AcademicAnswer>> GetAnswersWithUserNamesAsync(
            int academicQuestionId)
        {
            List<AcademicAnswer> answers = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
                SELECT
                    a.AcademicAnswerId,
                    a.AcademicQuestionId,
                    a.UserId,
                    a.UserRole,
                    a.AnswerText,
                    a.AnsweredAt,
                    a.IsActive,
                    CASE
                        WHEN a.UserRole = 'Student'
                            THEN s.StudentName
                        WHEN a.UserRole = 'Teacher'
                            THEN t.TeacherName
                    END AS UserName
                FROM AcademicAnswers a
                LEFT JOIN Students s
                    ON a.UserRole = 'Student'
                    AND a.UserId = s.StudentId
                LEFT JOIN Teachers t
                    ON a.UserRole = 'Teacher'
                    AND a.UserId = t.TeacherId
                WHERE a.AcademicQuestionId = @AcademicQuestionId
                  AND a.IsActive = 1
                ORDER BY a.AnsweredAt ASC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AcademicQuestionId", academicQuestionId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                answers.Add(new AcademicAnswer
                {
                    AcademicAnswerId = reader.GetInt32(0),
                    AcademicQuestionId = reader.GetInt32(1),
                    UserId = reader.GetInt32(2),
                    UserRole = reader.GetString(3),
                    AnswerText = reader.GetString(4),
                    AnsweredAt = reader.GetDateTime(5),
                    IsActive = reader.GetBoolean(6),
                    UserName = reader.IsDBNull(7)
                        ? "Unknown User"
                        : reader.GetString(7)
                });
            }

            return answers;
        }
    }
}
