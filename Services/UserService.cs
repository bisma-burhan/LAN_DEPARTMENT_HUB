using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.Services
{
    public class UserService
    {
            private readonly DatabaseConnection _databaseConnection;
            private readonly PasswordHasher<ApplicationUser> _passwordHasher;

            public UserService(DatabaseConnection databaseConnection)
            {
                _databaseConnection = databaseConnection;
                _passwordHasher = new PasswordHasher<ApplicationUser>();
            }

        // Register a new user
        public async Task<bool> RegisterUserAsync(
            string fullName, string email, string password, string role)
        {
            var user = new ApplicationUser
            {
                FullName = fullName,
                Email = email,
                Role = role
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, password);

            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"INSERT INTO Users
                (FullName, Email, PasswordHash, Role)
                VALUES (@FullName, @Email, @PasswordHash, @Role)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FullName", fullName);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@Role", role);

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }




        public async Task<ApplicationUser?> LoginUserAsync(
            string email, string password)
        {
            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"SELECT UserID, FullName, Email,
                     PasswordHash, Role, CreatedAt
                     FROM Users
                     WHERE Email = @Email";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", email);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var user = new ApplicationUser
                {
                    UserID = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    Role = reader.GetString(4),
                    CreatedAt = reader.GetDateTime(5)
                };

                var result = _passwordHasher.VerifyHashedPassword(
                    user, user.PasswordHash, password);

                if (result != PasswordVerificationResult.Failed)
                {
                    user.PasswordHash = "";
                    return user;
                }
            }

            return null;
        }
    }
}
    



