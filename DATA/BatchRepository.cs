
using Microsoft.Data.SqlClient;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DATA
{
    public class BatchRepository
    {
        private readonly DatabaseConnection _database;

        public BatchRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public async Task<List<Batch>> GetAllAsync()
        {
            List<Batch> batches = new List<Batch>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        B.BatchId,
                        B.ProgramId,
                        P.ProgramName,
                        B.BatchName,
                        B.StartYear,
                        B.EndYear,
                        B.IsActive
                    FROM Batches B
                    INNER JOIN Programs P
                        ON B.ProgramId = P.ProgramId
                    ORDER BY B.StartYear DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        batches.Add(new Batch
                        {
                            BatchId = reader.GetInt32(0),
                            ProgramId = reader.GetInt32(1),
                            ProgramName = reader.GetString(2),
                            BatchName = reader.GetString(3),

                            StartYear = reader.IsDBNull(4)
                                ? null : reader.GetInt32(4),

                            EndYear = reader.IsDBNull(5)
                                ? null : reader.GetInt32(5),

                            IsActive = reader.GetBoolean(6)
                        });
                    }
                }
            }

            return batches;
        }

        public async Task<bool> AddAsync(Batch batch)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Batches
                    (ProgramId, BatchName, StartYear, EndYear, IsActive)
                    VALUES
                    (@ProgramId, @BatchName, @StartYear, @EndYear, @IsActive)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProgramId", batch.ProgramId);
                    command.Parameters.AddWithValue("@BatchName", batch.BatchName);
                    command.Parameters.AddWithValue("@StartYear",
                        (object?)batch.StartYear ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndYear",
                        (object?)batch.EndYear ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", batch.IsActive);

                    int result = await command.ExecuteNonQueryAsync();
                    return result > 0;
                }
            }
        }

        public async Task<bool> UpdateAsync(Batch batch)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    UPDATE Batches
                    SET ProgramId = @ProgramId,
                        BatchName = @BatchName,
                        StartYear = @StartYear,
                        EndYear = @EndYear,
                        IsActive = @IsActive
                    WHERE BatchId = @BatchId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batch.BatchId);
                    command.Parameters.AddWithValue("@ProgramId", batch.ProgramId);
                    command.Parameters.AddWithValue("@BatchName", batch.BatchName);
                    command.Parameters.AddWithValue("@StartYear",
                        (object?)batch.StartYear ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndYear",
                        (object?)batch.EndYear ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", batch.IsActive);

                    int result = await command.ExecuteNonQueryAsync();
                    return result > 0;
                }
            }
        }

        public async Task<bool> DeleteAsync(int batchId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    IF EXISTS (
                        SELECT 1 FROM Sections
                        WHERE BatchId = @BatchId
                    )
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        DELETE FROM Batches
                        WHERE BatchId = @BatchId;

                        SELECT @@ROWCOUNT;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BatchId", batchId);

                    int result = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return result > 0;
                }
            }
        }
    }
}
