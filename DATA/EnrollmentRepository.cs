
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class EnrollmentRepository
    {
        private readonly DatabaseConnection _database;

        public EnrollmentRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL ENROLLMENTS
        public async Task<List<Enrollment>> GetAllAsync()
        {
            List<Enrollment> enrollments = new List<Enrollment>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT EnrollmentId, StudentId, CourseId,
                           EnrollmentDate, Status
                    FROM Enrollments
                    ORDER BY EnrollmentDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        enrollments.Add(new Enrollment
                        {
                            EnrollmentId = reader.GetInt32(0),
                            StudentId = reader.GetInt32(1),
                            CourseId = reader.GetInt32(2),
                            EnrollmentDate = reader.GetDateTime(3),
                            Status = reader.GetString(4)
                        });
                    }
                }
            }

            return enrollments;
        }

        // ADD ENROLLMENT
        public async Task<bool> AddAsync(Enrollment enrollment)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Enrollments
                    (StudentId, CourseId, Status)
                    VALUES
                    (@StudentId, @CourseId, @Status)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@StudentId", enrollment.StudentId);

                    command.Parameters.AddWithValue(
                        "@CourseId", enrollment.CourseId);

                    command.Parameters.AddWithValue(
                        "@Status", enrollment.Status);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // UPDATE ENROLLMENT STATUS
        public async Task<bool> UpdateAsync(Enrollment enrollment)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Enrollments
                    SET StudentId = @StudentId,
                        CourseId = @CourseId,
                        Status = @Status
                    WHERE EnrollmentId = @EnrollmentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@EnrollmentId", enrollment.EnrollmentId);

                    command.Parameters.AddWithValue(
                        "@StudentId", enrollment.StudentId);

                    command.Parameters.AddWithValue(
                        "@CourseId", enrollment.CourseId);

                    command.Parameters.AddWithValue(
                        "@Status", enrollment.Status);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // DELETE ENROLLMENT
        public async Task<bool> DeleteAsync(int enrollmentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    DELETE FROM Enrollments
                    WHERE EnrollmentId = @EnrollmentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@EnrollmentId", enrollmentId);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // GET ENROLLMENT BY ID
        public async Task<Enrollment?> GetByIdAsync(int enrollmentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT EnrollmentId, StudentId, CourseId,
                   EnrollmentDate, Status
            FROM Enrollments
            WHERE EnrollmentId = @EnrollmentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnrollmentId", enrollmentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Enrollment
                            {
                                EnrollmentId = reader.GetInt32(0),
                                StudentId = reader.GetInt32(1),
                                CourseId = reader.GetInt32(2),
                                EnrollmentDate = reader.GetDateTime(3),
                                Status = reader.GetString(4)
                            };
                        }
                    }
                }

            }

            return null;
        }

        // GET ENROLLMENTS BY STUDENT ID
        public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            List<Enrollment> enrollments = new List<Enrollment>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT e.EnrollmentId,
                   e.StudentId,
                   e.CourseId,
                   e.EnrollmentDate,
                   e.Status,
                   c.CourseName,
                   c.CourseCode,
                   c.CreditHours
            FROM Enrollments e
            INNER JOIN Courses c
                ON e.CourseId = c.CourseId
            WHERE e.StudentId = @StudentId
            ORDER BY e.EnrollmentDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            enrollments.Add(new Enrollment
                            {
                                EnrollmentId = reader.GetInt32(0),
                                StudentId = reader.GetInt32(1),
                                CourseId = reader.GetInt32(2),
                                EnrollmentDate = reader.GetDateTime(3),
                                Status = reader.GetString(4),
                                CourseName = reader.GetString(5),
                                CourseCode = reader.GetString(6),
                                CreditHours = reader.GetInt32(7)
                            });
                        }
                    }
                }
            }

            return enrollments;
        }


    }
}

