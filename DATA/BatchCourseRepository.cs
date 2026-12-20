
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class BatchCourseRepository
    {
        private readonly DatabaseConnection _database;

        public BatchCourseRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL BATCH COURSE ASSIGNMENTS
        public async Task<List<BatchCourse>> GetAllAsync()
        {
            List<BatchCourse> assignments = new();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT bc.BatchCourseId,
                           bc.BatchId,
                           bc.CourseId,
                           bc.SemesterNumber,
                           b.BatchName,
                           c.CourseName,
                           c.CourseCode
                    FROM BatchCourses bc
                    INNER JOIN Batches b
                        ON bc.BatchId = b.BatchId
                    INNER JOIN Courses c
                        ON bc.CourseId = c.CourseId
                    ORDER BY b.BatchName,
                             bc.SemesterNumber,
                             c.CourseName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        assignments.Add(new BatchCourse
                        {
                            BatchCourseId = reader.GetInt32(0),
                            BatchId = reader.GetInt32(1),
                            CourseId = reader.GetInt32(2),
                            SemesterNumber = reader.GetInt32(3),
                            BatchName = reader.GetString(4),
                            CourseName = reader.GetString(5),
                            CourseCode = reader.GetString(6)
                        });
                    }
                }
            }

            return assignments;
        }

        // ASSIGN COURSE TO BATCH AND SEMESTER
        public async Task<bool> AddAsync(BatchCourse batchCourse)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO BatchCourses
                        (BatchId, CourseId, SemesterNumber)
                    SELECT b.BatchId,
                           c.CourseId,
                           @SemesterNumber
                    FROM Batches b
                    INNER JOIN Courses c
                        ON b.ProgramId = c.ProgramId
                    WHERE b.BatchId = @BatchId
                      AND c.CourseId = @CourseId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@BatchId", batchCourse.BatchId);

                    command.Parameters.AddWithValue(
                        "@CourseId", batchCourse.CourseId);

                    command.Parameters.AddWithValue(
                        "@SemesterNumber", batchCourse.SemesterNumber);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // GET COURSES FOR A STUDENT'S BATCH AND CURRENT SEMESTER
        public async Task<List<Course>> GetCoursesForStudentAsync(int studentId)
        {
            List<Course> courses = new();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT c.CourseId,
                           c.ProgramId,
                           c.CourseCode,
                           c.CourseName,
                           c.CreditHours,
                           c.Description,
                           c.IsActive,
                           c.CreatedAt
                    FROM Students s
                    INNER JOIN Batches b
                        ON s.BatchId = b.BatchId
                    INNER JOIN BatchCourses bc
                        ON b.BatchId = bc.BatchId
                    INNER JOIN Courses c
                        ON bc.CourseId = c.CourseId
                    WHERE s.StudentId = @StudentId
                      AND c.IsActive = 1
                      AND c.ProgramId = b.ProgramId
                      AND bc.SemesterNumber = s.CurrentSemester
                    ORDER BY c.CourseName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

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
                                    ? null
                                    : reader.GetString(5),
                                IsActive = reader.GetBoolean(6),
                                CreatedAt = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }

            return courses;
        }
    }
}
