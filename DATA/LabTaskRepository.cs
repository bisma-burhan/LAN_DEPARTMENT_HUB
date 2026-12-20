
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class LabTaskRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public LabTaskRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Get all lab tasks
        public async Task<List<LabTask>> GetAllAsync()
        {
            var labTasks = new List<LabTask>();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT LabTaskId, TeacherCourseId, Title,
                       Description, AssignedDate, DueDate,
                       TotalMarks, CreatedAt
                FROM LabTasks
                ORDER BY LabTaskId DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                labTasks.Add(new LabTask
                {
                    LabTaskId = reader.GetInt32(0),
                    TeacherCourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    AssignedDate = reader.GetDateTime(4),
                    DueDate = reader.GetDateTime(5),
                    TotalMarks = reader.GetDecimal(6),
                    CreatedAt = reader.GetDateTime(7)
                });
            }

            return labTasks;
        }

        // Add a new lab task
        public async Task<bool> AddAsync(LabTask labTask)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO LabTasks
                (TeacherCourseId, Title, Description,
                 AssignedDate, DueDate, TotalMarks)
                VALUES
                (@TeacherCourseId, @Title, @Description,
                 @AssignedDate, @DueDate, @TotalMarks)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherCourseId", labTask.TeacherCourseId);
            command.Parameters.AddWithValue("@Title", labTask.Title);
            command.Parameters.AddWithValue("@Description",
                (object?)labTask.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@AssignedDate", labTask.AssignedDate);
            command.Parameters.AddWithValue("@DueDate", labTask.DueDate);
            command.Parameters.AddWithValue("@TotalMarks", labTask.TotalMarks);

            return await command.ExecuteNonQueryAsync() > 0;
        }


        // Get lab tasks created by a specific teacher
        public async Task<List<LabTask>> GetByTeacherIdAsync(int teacherId)
        {
            var labTasks = new List<LabTask>();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT L.LabTaskId, L.TeacherCourseId, L.Title,
               L.Description, L.AssignedDate, L.DueDate,
               L.TotalMarks, L.CreatedAt
        FROM LabTasks L
        INNER JOIN TeacherCourses TC
            ON L.TeacherCourseId = TC.TeacherCourseId
        WHERE TC.TeacherId = @TeacherId
        ORDER BY L.LabTaskId DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                labTasks.Add(new LabTask
                {
                    LabTaskId = reader.GetInt32(0),
                    TeacherCourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    AssignedDate = reader.GetDateTime(4),
                    DueDate = reader.GetDateTime(5),
                    TotalMarks = reader.GetDecimal(6),
                    CreatedAt = reader.GetDateTime(7)
                });
            }

            return labTasks;
        }


        // Get one lab task belonging to a specific teacher
        public async Task<LabTask?> GetByIdAndTeacherIdAsync(
            int labTaskId, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT L.LabTaskId, L.TeacherCourseId, L.Title,
               L.Description, L.AssignedDate, L.DueDate,
               L.TotalMarks, L.CreatedAt
        FROM LabTasks L
        INNER JOIN TeacherCourses TC
            ON L.TeacherCourseId = TC.TeacherCourseId
        WHERE L.LabTaskId = @LabTaskId
          AND TC.TeacherId = @TeacherId";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LabTaskId", labTaskId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new LabTask
                {
                    LabTaskId = reader.GetInt32(0),
                    TeacherCourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    AssignedDate = reader.GetDateTime(4),
                    DueDate = reader.GetDateTime(5),
                    TotalMarks = reader.GetDecimal(6),
                    CreatedAt = reader.GetDateTime(7)
                };
            }

            return null;
        }

        // Update an existing lab task
        public async Task<bool> UpdateAsync(LabTask labTask, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        UPDATE L
        SET L.TeacherCourseId = @TeacherCourseId,
            L.Title = @Title,
            L.Description = @Description,
            L.AssignedDate = @AssignedDate,
            L.DueDate = @DueDate,
            L.TotalMarks = @TotalMarks
        FROM LabTasks L
        INNER JOIN TeacherCourses TC
            ON L.TeacherCourseId = TC.TeacherCourseId
        WHERE L.LabTaskId = @LabTaskId
          AND TC.TeacherId = @TeacherId
          AND EXISTS
          (
              SELECT 1
              FROM TeacherCourses TC2
              WHERE TC2.TeacherCourseId = @TeacherCourseId
                AND TC2.TeacherId = @TeacherId
          )";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LabTaskId", labTask.LabTaskId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);
            command.Parameters.AddWithValue("@TeacherCourseId", labTask.TeacherCourseId);
            command.Parameters.AddWithValue("@Title", labTask.Title);
            command.Parameters.AddWithValue("@Description",
                (object?)labTask.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@AssignedDate", labTask.AssignedDate);
            command.Parameters.AddWithValue("@DueDate", labTask.DueDate);
            command.Parameters.AddWithValue("@TotalMarks", labTask.TotalMarks);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // Delete a lab task belonging to a specific teacher
        public async Task<bool> DeleteAsync(int labTaskId, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        DELETE L
        FROM LabTasks L
        INNER JOIN TeacherCourses TC
            ON L.TeacherCourseId = TC.TeacherCourseId
        WHERE L.LabTaskId = @LabTaskId
          AND TC.TeacherId = @TeacherId";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LabTaskId", labTaskId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            return await command.ExecuteNonQueryAsync() > 0;
        }


    }
}
