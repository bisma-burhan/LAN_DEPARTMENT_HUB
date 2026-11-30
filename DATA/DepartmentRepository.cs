
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class DepartmentRepository
    {
        private readonly DatabaseConnection _database;

        public DepartmentRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL DEPARTMENTS
        public async Task<List<Department>> GetAllAsync()
        {
            List<Department> departments = new List<Department>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT DepartmentId, DepartmentName,
                           Description, IsActive
                    FROM Departments
                    ORDER BY DepartmentName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        departments.Add(new Department
                        {
                            DepartmentId = reader.GetInt32(0),
                            DepartmentName = reader.GetString(1),
                            Description = reader.IsDBNull(2)
                                ? null : reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        });
                    }
                }
            }

            return departments;
        }

        // ADD DEPARTMENT
        public async Task<bool> AddAsync(Department department)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Departments
                    (DepartmentName, Description, IsActive)
                    VALUES
                    (@DepartmentName, @Description, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DepartmentName", department.DepartmentName);

                    command.Parameters.AddWithValue(
                        "@Description",
                        (object?)department.Description ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@IsActive", department.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // UPDATE DEPARTMENT
        public async Task<bool> UpdateAsync(Department department)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Departments
                    SET DepartmentName = @DepartmentName,
                        Description = @Description,
                        IsActive = @IsActive
                    WHERE DepartmentId = @DepartmentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DepartmentId", department.DepartmentId);

                    command.Parameters.AddWithValue(
                        "@DepartmentName", department.DepartmentName);

                    command.Parameters.AddWithValue(
                        "@Description",
                        (object?)department.Description ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@IsActive", department.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        // DELETE DEPARTMENT
        public async Task<bool> DeleteAsync(int departmentId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    IF EXISTS (
                        SELECT 1 FROM Programs
                        WHERE DepartmentId = @DepartmentId
                    )
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        DELETE FROM Departments
                        WHERE DepartmentId = @DepartmentId;

                        SELECT @@ROWCOUNT;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DepartmentId", departmentId);

                    int result = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return result > 0;
                }
            }
        }
    }
}
