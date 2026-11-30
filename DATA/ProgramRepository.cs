
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class ProgramRepository
    {
        private readonly DatabaseConnection _database;

        public ProgramRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public async Task<List<AcademicProgram>> GetAllAsync()
        {
            List<AcademicProgram> programs = new List<AcademicProgram>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT ProgramId, DepartmentId, ProgramName,
                           Duration, IsActive
                    FROM Programs
                    ORDER BY ProgramName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        programs.Add(new AcademicProgram
                        {
                            ProgramId = reader.GetInt32(0),
                            DepartmentId = reader.GetInt32(1),
                            ProgramName = reader.GetString(2),
                            Duration = reader.IsDBNull(3)
                                ? null : reader.GetInt32(3),
                            IsActive = reader.GetBoolean(4)
                        });
                    }
                }
            }

            return programs;
        }

        public async Task<bool> AddAsync(AcademicProgram program)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Programs
                    (DepartmentId, ProgramName, Duration, IsActive)
                    VALUES
                    (@DepartmentId, @ProgramName, @Duration, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DepartmentId", program.DepartmentId);

                    command.Parameters.AddWithValue(
                        "@ProgramName", program.ProgramName);

                    command.Parameters.AddWithValue(
                        "@Duration",
                        (object?)program.Duration ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@IsActive", program.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        public async Task<bool> UpdateAsync(AcademicProgram program)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            UPDATE Programs
            SET DepartmentId = @DepartmentId,
                ProgramName = @ProgramName,
                Duration = @Duration,
                IsActive = @IsActive
            WHERE ProgramId = @ProgramId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ProgramId", program.ProgramId);

                    command.Parameters.AddWithValue(
                        "@DepartmentId", program.DepartmentId);

                    command.Parameters.AddWithValue(
                        "@ProgramName", program.ProgramName);

                    command.Parameters.AddWithValue(
                        "@Duration",
                        (object?)program.Duration ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@IsActive", program.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        public async Task<bool> DeleteAsync(int programId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            IF EXISTS (
                SELECT 1 FROM Batches
                WHERE ProgramId = @ProgramId
            )
            BEGIN
                SELECT 0;
            END
            ELSE
            BEGIN
                DELETE FROM Programs
                WHERE ProgramId = @ProgramId;

                SELECT @@ROWCOUNT;
            END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProgramId", programId);

                    int result = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return result > 0;
                }
            }
        }

    }
}

