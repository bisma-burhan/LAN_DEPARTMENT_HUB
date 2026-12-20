
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class TeacherRepository
    {
        private readonly DatabaseConnection _database;

        public TeacherRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL TEACHERS
        public async Task<List<Teacher>> GetAllAsync()
        {
            List<Teacher> teachers = new();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT TeacherId, EmployeeNumber,
                           TeacherName, Email, Phone,
                           Designation, IsActive, CreatedAt
                    FROM Teachers
                    ORDER BY TeacherName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        teachers.Add(new Teacher
                        {
                            TeacherId = reader.GetInt32(0),
                            EmployeeNumber = reader.GetString(1),
                            TeacherName = reader.GetString(2),
                            Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                            Designation = reader.IsDBNull(5) ? null : reader.GetString(5),
                            IsActive = reader.GetBoolean(6),
                            CreatedAt = reader.GetDateTime(7)
                        });
                    }
                }
            }

            return teachers;
        }

        // GET TEACHER BY ID
        public async Task<Teacher?> GetByIdAsync(int teacherId)
        {
            if (teacherId <= 0)
                return null;

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT TeacherId, EmployeeNumber,
                           TeacherName, Email, Phone,
                           Designation, IsActive, CreatedAt
                    FROM Teachers
                    WHERE TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Teacher
                            {
                                TeacherId = reader.GetInt32(0),
                                EmployeeNumber = reader.GetString(1),
                                TeacherName = reader.GetString(2),
                                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Designation = reader.IsDBNull(5) ? null : reader.GetString(5),
                                IsActive = reader.GetBoolean(6),
                                CreatedAt = reader.GetDateTime(7)
                            };
                        }
                    }
                }
            }

            return null;
        }

        // ADD TEACHER
        public async Task<bool> AddAsync(Teacher teacher)
        {
            if (teacher == null ||
                string.IsNullOrWhiteSpace(teacher.EmployeeNumber) ||
                string.IsNullOrWhiteSpace(teacher.TeacherName))
                return false;

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Teachers
                    (EmployeeNumber, TeacherName, Email,
                     Phone, Designation, IsActive)
                    VALUES
                    (@EmployeeNumber, @TeacherName, @Email,
                     @Phone, @Designation, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeNumber", teacher.EmployeeNumber);
                    command.Parameters.AddWithValue("@TeacherName", teacher.TeacherName);
                    command.Parameters.AddWithValue("@Email", (object?)teacher.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object?)teacher.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Designation", (object?)teacher.Designation ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", teacher.IsActive);

                    return await command.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        // UPDATE TEACHER
        public async Task<bool> UpdateAsync(Teacher teacher)
        {
            if (teacher == null ||
                teacher.TeacherId <= 0 ||
                string.IsNullOrWhiteSpace(teacher.EmployeeNumber) ||
                string.IsNullOrWhiteSpace(teacher.TeacherName))
                return false;

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Teachers
                    SET EmployeeNumber = @EmployeeNumber,
                        TeacherName = @TeacherName,
                        Email = @Email,
                        Phone = @Phone,
                        Designation = @Designation,
                        IsActive = @IsActive
                    WHERE TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacher.TeacherId);
                    command.Parameters.AddWithValue("@EmployeeNumber", teacher.EmployeeNumber);
                    command.Parameters.AddWithValue("@TeacherName", teacher.TeacherName);
                    command.Parameters.AddWithValue("@Email", (object?)teacher.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object?)teacher.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Designation", (object?)teacher.Designation ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", teacher.IsActive);

                    return await command.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        // DELETE TEACHER
        public async Task<bool> DeleteAsync(int teacherId)
        {
            if (teacherId <= 0)
                return false;

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    DELETE FROM Teachers
                    WHERE TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    return await command.ExecuteNonQueryAsync() > 0;
                }
            }
        }
    }
}
