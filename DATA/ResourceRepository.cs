
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class ResourceRepository
    {
        private readonly DatabaseConnection _database;

        public ResourceRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // 1. Add a new resource
        public async Task<bool> AddResourceAsync(Resource resource)
        {
            using SqlConnection connection = _database.GetConnection();

            string query = @"
                INSERT INTO Resources
                (
                    TeacherCourseId,
                    Title,
                    Description,
                    OriginalFileName,
                    StoredFileName,
                    ContentType,
                    FileSize
                )
                VALUES
                (
                    @TeacherCourseId,
                    @Title,
                    @Description,
                    @OriginalFileName,
                    @StoredFileName,
                    @ContentType,
                    @FileSize
                )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TeacherCourseId", resource.TeacherCourseId);

            command.Parameters.AddWithValue(
                "@Title", resource.Title);

            command.Parameters.AddWithValue(
                "@Description", (object?)resource.Description ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@OriginalFileName", resource.OriginalFileName);

            command.Parameters.AddWithValue(
                "@StoredFileName", resource.StoredFileName);

            command.Parameters.AddWithValue(
                "@ContentType", resource.ContentType);

            command.Parameters.AddWithValue(
                "@FileSize", resource.FileSize);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // 2. Get all active resources
        public async Task<List<Resource>> GetAllResourcesAsync()
        {
            List<Resource> resources = new List<Resource>();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
                SELECT *
                FROM Resources
                WHERE IsActive = 1
                ORDER BY UploadedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                Resource resource = new Resource
                {
                    ResourceId = reader.GetInt32(reader.GetOrdinal("ResourceId")),

                    TeacherCourseId = reader.GetInt32(
                        reader.GetOrdinal("TeacherCourseId")),

                    Title = reader.GetString(reader.GetOrdinal("Title")),

                    Description = reader.IsDBNull(
                        reader.GetOrdinal("Description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Description")),

                    OriginalFileName = reader.GetString(
                        reader.GetOrdinal("OriginalFileName")),

                    StoredFileName = reader.GetString(
                        reader.GetOrdinal("StoredFileName")),

                    ContentType = reader.GetString(
                        reader.GetOrdinal("ContentType")),

                    FileSize = reader.GetInt64(
                        reader.GetOrdinal("FileSize")),

                    UploadedAt = reader.GetDateTime(
                        reader.GetOrdinal("UploadedAt")),

                    IsActive = reader.GetBoolean(
                        reader.GetOrdinal("IsActive"))
                };

                resources.Add(resource);
            }

            return resources;
        }


        public async Task<List<Resource>> GetResourcesByTeacherAsync(int teacherId)
        {
            List<Resource> resources = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
        SELECT
            r.ResourceId,
            r.TeacherCourseId,
            r.Title,
            r.Description,
            r.OriginalFileName,
            r.StoredFileName,
            r.ContentType,
            r.FileSize,
            r.UploadedAt,
            r.IsActive
        FROM Resources r
        INNER JOIN TeacherCourses tc
            ON r.TeacherCourseId = tc.TeacherCourseId
        WHERE tc.TeacherId = @TeacherId
            AND r.IsActive = 1
        ORDER BY r.UploadedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherId", teacherId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                resources.Add(new Resource
                {
                    ResourceId = Convert.ToInt32(reader["ResourceId"]),
                    TeacherCourseId = Convert.ToInt32(reader["TeacherCourseId"]),
                    Title = reader["Title"].ToString()!,
                    Description = reader["Description"] == DBNull.Value
                        ? null : reader["Description"].ToString(),
                    OriginalFileName = reader["OriginalFileName"].ToString()!,
                    StoredFileName = reader["StoredFileName"].ToString()!,
                    ContentType = reader["ContentType"].ToString()!,
                    FileSize = Convert.ToInt64(reader["FileSize"]),
                    UploadedAt = Convert.ToDateTime(reader["UploadedAt"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }

            return resources;
        }

        public async Task<Resource?> GetResourceForTeacherAsync(
    int resourceId, int teacherId)
        {
            using SqlConnection connection = _database.GetConnection();

            string query = @"
        SELECT
            r.ResourceId,
            r.TeacherCourseId,
            r.Title,
            r.Description,
            r.OriginalFileName,
            r.StoredFileName,
            r.ContentType,
            r.FileSize,
            r.UploadedAt,
            r.IsActive
        FROM Resources r
        INNER JOIN TeacherCourses tc
            ON r.TeacherCourseId = tc.TeacherCourseId
        WHERE r.ResourceId = @ResourceId
            AND tc.TeacherId = @TeacherId
            AND r.IsActive = 1";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ResourceId", resourceId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Resource
                {
                    ResourceId = Convert.ToInt32(reader["ResourceId"]),
                    TeacherCourseId = Convert.ToInt32(reader["TeacherCourseId"]),
                    Title = reader["Title"].ToString()!,
                    Description = reader["Description"] == DBNull.Value
                        ? null
                        : reader["Description"].ToString(),
                    OriginalFileName = reader["OriginalFileName"].ToString()!,
                    StoredFileName = reader["StoredFileName"].ToString()!,
                    ContentType = reader["ContentType"].ToString()!,
                    FileSize = Convert.ToInt64(reader["FileSize"]),
                    UploadedAt = Convert.ToDateTime(reader["UploadedAt"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }

            return null;
        }


        public async Task<List<Resource>> GetResourcesForStudentAsync(int studentId)
        {
            List<Resource> resources = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
        SELECT DISTINCT
            r.ResourceId,
            r.TeacherCourseId,
            r.Title,
            r.Description,
            r.OriginalFileName,
            r.StoredFileName,
            r.ContentType,
            r.FileSize,
            r.UploadedAt,
            r.IsActive
        FROM Resources r
        INNER JOIN TeacherCourses tc
            ON r.TeacherCourseId = tc.TeacherCourseId
        INNER JOIN BatchCourses bc
            ON tc.BatchCourseId = bc.BatchCourseId
        INNER JOIN Enrollments e
            ON e.CourseId = bc.CourseId
        INNER JOIN Students s
            ON s.StudentId = e.StudentId
            AND s.BatchId = bc.BatchId
        WHERE s.StudentId = @StudentId
            AND r.IsActive = 1
        ORDER BY r.UploadedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", studentId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                resources.Add(new Resource
                {
                    ResourceId = Convert.ToInt32(reader["ResourceId"]),
                    TeacherCourseId = Convert.ToInt32(reader["TeacherCourseId"]),
                    Title = reader["Title"].ToString()!,
                    Description = reader["Description"] == DBNull.Value
                        ? null
                        : reader["Description"].ToString(),
                    OriginalFileName = reader["OriginalFileName"].ToString()!,
                    StoredFileName = reader["StoredFileName"].ToString()!,
                    ContentType = reader["ContentType"].ToString()!,
                    FileSize = Convert.ToInt64(reader["FileSize"]),
                    UploadedAt = Convert.ToDateTime(reader["UploadedAt"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }

            return resources;
        }


        public async Task<Resource?> GetResourceForStudentAsync(
    int resourceId, int studentId)
        {
            using SqlConnection connection = _database.GetConnection();

            string query = @"
        SELECT
            r.ResourceId,
            r.TeacherCourseId,
            r.Title,
            r.Description,
            r.OriginalFileName,
            r.StoredFileName,
            r.ContentType,
            r.FileSize,
            r.UploadedAt,
            r.IsActive
        FROM Resources r
        INNER JOIN TeacherCourses tc
            ON r.TeacherCourseId = tc.TeacherCourseId
        INNER JOIN BatchCourses bc
            ON tc.BatchCourseId = bc.BatchCourseId
        INNER JOIN Enrollments e
            ON e.CourseId = bc.CourseId
        INNER JOIN Students s
            ON s.StudentId = e.StudentId
            AND s.BatchId = bc.BatchId
        WHERE r.ResourceId = @ResourceId
            AND s.StudentId = @StudentId
            AND r.IsActive = 1";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ResourceId", resourceId);
            command.Parameters.AddWithValue("@StudentId", studentId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Resource
                {
                    ResourceId = Convert.ToInt32(reader["ResourceId"]),
                    TeacherCourseId = Convert.ToInt32(reader["TeacherCourseId"]),
                    Title = reader["Title"].ToString()!,
                    Description = reader["Description"] == DBNull.Value
                        ? null
                        : reader["Description"].ToString(),
                    OriginalFileName = reader["OriginalFileName"].ToString()!,
                    StoredFileName = reader["StoredFileName"].ToString()!,
                    ContentType = reader["ContentType"].ToString()!,
                    FileSize = Convert.ToInt64(reader["FileSize"]),
                    UploadedAt = Convert.ToDateTime(reader["UploadedAt"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }

            return null;
        }

    }
}
