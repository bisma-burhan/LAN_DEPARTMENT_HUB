
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class SectionRepository
    {
        private readonly DatabaseConnection _database;

        public SectionRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public async Task<List<Section>> GetAllAsync()
        {
            List<Section> sections = new List<Section>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        S.SectionId,
                        S.BatchId,
                        B.BatchName,
                        P.ProgramName,
                        S.SectionName,
                        S.IsActive
                    FROM Sections S
                    INNER JOIN Batches B
                        ON S.BatchId = B.BatchId
                    INNER JOIN Programs P
                        ON B.ProgramId = P.ProgramId
                    ORDER BY S.SectionName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        sections.Add(new Section
                        {
                            SectionId = reader.GetInt32(0),
                            BatchId = reader.GetInt32(1),
                            BatchName = reader.GetString(2),
                            ProgramName = reader.GetString(3),
                            SectionName = reader.GetString(4),
                            IsActive = reader.GetBoolean(5)
                        });
                    }
                }
            }

            return sections;
        }

        public async Task<bool> AddAsync(Section section)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Sections
                    (BatchId, SectionName, IsActive)
                    VALUES
                    (@BatchId, @SectionName, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", section.BatchId);
                    command.Parameters.AddWithValue("@SectionName", section.SectionName);
                    command.Parameters.AddWithValue("@IsActive", section.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        public async Task<bool> UpdateAsync(Section section)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Sections
                    SET BatchId = @BatchId,
                        SectionName = @SectionName,
                        IsActive = @IsActive
                    WHERE SectionId = @SectionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", section.SectionId);
                    command.Parameters.AddWithValue("@BatchId", section.BatchId);
                    command.Parameters.AddWithValue("@SectionName", section.SectionName);
                    command.Parameters.AddWithValue("@IsActive", section.IsActive);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        public async Task<bool> DeleteAsync(int sectionId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    DELETE FROM Sections
                    WHERE SectionId = @SectionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectionId", sectionId);

                    int result = await command.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }
    }
}
