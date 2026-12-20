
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

        // REGISTER A NEW USER
        public async Task<bool> RegisterUserAsync(
            string fullName, string email, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(role))
            {
                return false;
            }

            if (role != "Admin" && role != "Teacher" && role != "Student")
                return false;

            var user = new ApplicationUser
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Role = role
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, password);

            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"
                INSERT INTO Users
                (FullName, Email, PasswordHash, Role)
                VALUES
                (@FullName, @Email, @PasswordHash, @Role)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FullName", user.FullName);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@Role", user.Role);

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        // LOGIN USER
        public async Task<ApplicationUser?> LoginUserAsync(
            string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"
                SELECT UserID, FullName, Email,
                       PasswordHash, Role, StudentId,
                       TeacherId, CreatedAt
                FROM Users
                WHERE Email = @Email";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", email.Trim());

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

                    StudentId = reader.IsDBNull(5)
                        ? null
                        : reader.GetInt32(5),

                    TeacherId = reader.IsDBNull(6)
                        ? null
                        : reader.GetInt32(6),

                    CreatedAt = reader.GetDateTime(7)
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

        // LINK A STUDENT RECORD WITH A LOGIN ACCOUNT
        public async Task<bool> LinkStudentAccountAsync(
            int userId, int studentId)
        {
            if (userId <= 0 || studentId <= 0)
                return false;

            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string query = @"
                UPDATE Users
                SET StudentId = @StudentId
                WHERE UserID = @UserID
                AND Role = 'Student'
                AND StudentId IS NULL
                AND EXISTS (
                    SELECT 1
                    FROM Students
                    WHERE StudentId = @StudentId
                )
                AND NOT EXISTS (
                    SELECT 1
                    FROM Users
                    WHERE StudentId = @StudentId
                )";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", userId);
            command.Parameters.AddWithValue("@StudentId", studentId);

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}
