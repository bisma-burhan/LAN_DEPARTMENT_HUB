
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class AssignmentRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        public AssignmentRepository(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        // Get all assignments
        public async Task<List<Assignment>> GetAllAsync()
        {
            var assignments = new List<Assignment>();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT AssignmentId, TeacherCourseId, Title,
                       Description, AssignedDate, DueDate,
                       TotalMarks, CreatedAt
                FROM Assignments
                ORDER BY AssignmentId DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                assignments.Add(new Assignment
                {
                    AssignmentId = reader.GetInt32(0),
                    TeacherCourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    AssignedDate = reader.GetDateTime(4),
                    DueDate = reader.GetDateTime(5),
                    TotalMarks = reader.GetDecimal(6),
                    CreatedAt = reader.GetDateTime(7)
                });
            }

            return assignments;
        }

        public async Task<List<Assignment>> GetByTeacherIdAsync(int teacherId)
        {
            var assignments = new List<Assignment>();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT A.AssignmentId,
               A.TeacherCourseId,
               A.Title,
               A.Description,
               A.AssignedDate,
               A.DueDate,
               A.TotalMarks,
               A.CreatedAt
        FROM Assignments A
        INNER JOIN TeacherCourses TC
            ON A.TeacherCourseId = TC.TeacherCourseId
        WHERE TC.TeacherId = @TeacherId
        ORDER BY A.AssignmentId DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                assignments.Add(new Assignment
                {
                    AssignmentId = reader.GetInt32(0),
                    TeacherCourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    AssignedDate = reader.GetDateTime(4),
                    DueDate = reader.GetDateTime(5),
                    TotalMarks = reader.GetDecimal(6),
                    CreatedAt = reader.GetDateTime(7)
                });
            }

            return assignments;
        }


        // Add a new assignment
        public async Task<bool> AddAsync(Assignment assignment)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Assignments
                (TeacherCourseId, Title, Description,
                 AssignedDate, DueDate, TotalMarks)
                VALUES
                (@TeacherCourseId, @Title, @Description,
                 @AssignedDate, @DueDate, @TotalMarks)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherCourseId", assignment.TeacherCourseId);
            command.Parameters.AddWithValue("@Title", assignment.Title);
            command.Parameters.AddWithValue("@Description",
                (object?)assignment.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@AssignedDate", assignment.AssignedDate);
            command.Parameters.AddWithValue("@DueDate", assignment.DueDate);
            command.Parameters.AddWithValue("@TotalMarks", assignment.TotalMarks);

            return await command.ExecuteNonQueryAsync() > 0;
        }


        // GET ONE ASSIGNMENT FOR EDITING
        public async Task<Assignment?> GetByIdAndTeacherIdAsync(
            int assignmentId, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT A.AssignmentId,
               A.TeacherCourseId,
               A.Title,
               A.Description,
               A.AssignedDate,
               A.DueDate,
               A.TotalMarks,
               A.CreatedAt
        FROM Assignments A
        INNER JOIN TeacherCourses TC
            ON A.TeacherCourseId = TC.TeacherCourseId
        WHERE A.AssignmentId = @AssignmentId
          AND TC.TeacherId = @TeacherId";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AssignmentId", assignmentId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Assignment
                {
                    AssignmentId = reader.GetInt32(0),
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

        // UPDATE ASSIGNMENT
        public async Task<bool> UpdateAsync(Assignment assignment, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        UPDATE Assignments
        SET Title = @Title,
            Description = @Description,
            AssignedDate = @AssignedDate,
            DueDate = @DueDate,
            TotalMarks = @TotalMarks
        WHERE AssignmentId = @AssignmentId
          AND TeacherCourseId IN
          (
              SELECT TeacherCourseId
              FROM TeacherCourses
              WHERE TeacherId = @TeacherId
          )";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", assignment.Title);
            command.Parameters.AddWithValue("@Description",
                (object?)assignment.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@AssignedDate", assignment.AssignedDate);
            command.Parameters.AddWithValue("@DueDate", assignment.DueDate);
            command.Parameters.AddWithValue("@TotalMarks", assignment.TotalMarks);
            command.Parameters.AddWithValue("@AssignmentId", assignment.AssignmentId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            return await command.ExecuteNonQueryAsync() > 0;
        }


        public async Task<bool> DeleteAsync(int assignmentId, int teacherId)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string query = @"
        DELETE FROM Assignments
        WHERE AssignmentId = @AssignmentId
          AND TeacherCourseId IN
          (
              SELECT TeacherCourseId
              FROM TeacherCourses
              WHERE TeacherId = @TeacherId
          )";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AssignmentId", assignmentId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            return await command.ExecuteNonQueryAsync() > 0;
        }


    }
}
