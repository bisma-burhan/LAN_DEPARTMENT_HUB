
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class CourseRepository
    {
        private readonly DatabaseConnection _database;

        public CourseRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL COURSES
        public async Task<List<Course>> GetAllAsync()
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT CourseId, ProgramId, CourseCode,
                           CourseName, CreditHours, Description,
                           IsActive, CreatedAt
                    FROM Courses
                    ORDER BY CourseName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            ProgramId = reader.GetInt32(1),
                            CourseCode = reader.GetString(2),
                            CourseName = reader.GetString(3),
                            CreditHours = reader.GetInt32(4),
                            Description = reader.IsDBNull(5)
                                ? null : reader.GetString(5),
                            IsActive = reader.GetBoolean(6),
                            CreatedAt = reader.GetDateTime(7)
                        });
                    }
                }
            }

            return courses;
        }

        // GET COURSE BY ID
        public async Task<Course?> GetByIdAsync(int courseId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT CourseId, ProgramId, CourseCode,
                           CourseName, CreditHours, Description,
                           IsActive, CreatedAt
                    FROM Courses
                    WHERE CourseId = @CourseId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", courseId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Course
                            {
                                CourseId = reader.GetInt32(0),
                                ProgramId = reader.GetInt32(1),
                                CourseCode = reader.GetString(2),
                                CourseName = reader.GetString(3),
                                CreditHours = reader.GetInt32(4),
                                Description = reader.IsDBNull(5)
                                    ? null : reader.GetString(5),
                                IsActive = reader.GetBoolean(6),
                                CreatedAt = reader.GetDateTime(7)
                            };
                        }
                    }
                }
            }

            return null;
        }

        // ADD COURSE
        public async Task<bool> AddAsync(Course course)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Courses
                    (ProgramId, CourseCode, CourseName,
                     CreditHours, Description, IsActive)
                    VALUES
                    (@ProgramId, @CourseCode, @CourseName,
                     @CreditHours, @Description, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProgramId", course.ProgramId);
                    command.Parameters.AddWithValue("@CourseCode", course.CourseCode);
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@CreditHours", course.CreditHours);
                    command.Parameters.AddWithValue("@Description",
                        (object?)course.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", course.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // UPDATE COURSE
        public async Task<bool> UpdateAsync(Course course)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Courses
                    SET ProgramId = @ProgramId,
                        CourseCode = @CourseCode,
                        CourseName = @CourseName,
                        CreditHours = @CreditHours,
                        Description = @Description,
                        IsActive = @IsActive
                    WHERE CourseId = @CourseId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", course.CourseId);
                    command.Parameters.AddWithValue("@ProgramId", course.ProgramId);
                    command.Parameters.AddWithValue("@CourseCode", course.CourseCode);
                    command.Parameters.AddWithValue("@CourseName", course.CourseName);
                    command.Parameters.AddWithValue("@CreditHours", course.CreditHours);
                    command.Parameters.AddWithValue("@Description",
                        (object?)course.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", course.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // DELETE COURSE
        public async Task<bool> DeleteAsync(int courseId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    IF EXISTS (
                        SELECT 1 FROM Enrollments
                        WHERE CourseId = @CourseId
                    )
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        DELETE FROM Courses
                        WHERE CourseId = @CourseId;

                        SELECT @@ROWCOUNT;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CourseId", courseId);

                    int result = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return result > 0;
                }
            }
        }

        // GET ACTIVE COURSES FOR STUDENTS
        public async Task<List<Course>> GetActiveCoursesAsync()
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT CourseId, ProgramId, CourseCode,
                   CourseName, CreditHours, Description,
                   IsActive, CreatedAt
            FROM Courses
            WHERE IsActive = 1
            ORDER BY CourseName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            ProgramId = reader.GetInt32(1),
                            CourseCode = reader.GetString(2),
                            CourseName = reader.GetString(3),
                            CreditHours = reader.GetInt32(4),
                            Description = reader.IsDBNull(5)
                                ? null : reader.GetString(5),
                            IsActive = reader.GetBoolean(6),
                            CreatedAt = reader.GetDateTime(7)
                        });
                    }
                }
            }

            return courses;
        }

    }
}
