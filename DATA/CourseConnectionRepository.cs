
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class CourseConnectionRepository
    {
        private readonly DatabaseConnection _database;

        public CourseConnectionRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL COURSE CONNECTIONS
        public async Task<List<CourseConnection>> GetAllAsync()
        {
            List<CourseConnection> connections = new();

            using SqlConnection connection = _database.GetConnection();

            await connection.OpenAsync();

            string query = @"
                SELECT ConnectionId, FromCourseId, ToCourseId
                FROM CourseConnections";

            using SqlCommand command = new SqlCommand(query, connection);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                connections.Add(new CourseConnection
                {
                    ConnectionId = Convert.ToInt32(reader["ConnectionId"]),
                    FromCourseId = Convert.ToInt32(reader["FromCourseId"]),
                    ToCourseId = Convert.ToInt32(reader["ToCourseId"])
                });
            }

            return connections;
        }

        // ADD COURSE CONNECTION
        public async Task<bool> AddAsync(int fromCourseId, int toCourseId)
        {
            using SqlConnection connection = _database.GetConnection();

            await connection.OpenAsync();

            string query = @"
                INSERT INTO CourseConnections
                (FromCourseId, ToCourseId)
                VALUES
                (@FromCourseId, @ToCourseId)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FromCourseId", fromCourseId);
            command.Parameters.AddWithValue("@ToCourseId", toCourseId);

            return await command.ExecuteNonQueryAsync() > 0;
        }
    }
}
