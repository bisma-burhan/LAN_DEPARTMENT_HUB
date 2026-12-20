
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.Pages.Users
{
    [Authorize(Roles = "Admin")]
    public class LinkStudentModel : PageModel
    {
        private readonly DatabaseConnection _databaseConnection;
        private readonly LAN_Department_Hub.Services.UserService _userService;

        public LinkStudentModel(
            DatabaseConnection databaseConnection,
            LAN_Department_Hub.Services.UserService userService)
        {
            _databaseConnection = databaseConnection;
            _userService = userService;
        }

        public List<ApplicationUser> StudentUsers { get; set; } = new();

        public List<Student> Students { get; set; } = new();

        [BindProperty]
        public int UserId { get; set; }

        [BindProperty]
        public int StudentId { get; set; }

        public string Message { get; set; } = "";

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool linked = await _userService.LinkStudentAccountAsync(
                UserId, StudentId);

            Message = linked
                ? "Student account linked successfully."
                : "Linking failed. Check the selected account and student record.";

            await LoadDataAsync();

            return Page();
        }

        private async Task LoadDataAsync()
        {
            StudentUsers.Clear();
            Students.Clear();

            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string userQuery = @"
                SELECT UserID, FullName, Email, Role
                FROM Users
                WHERE Role = 'Student'
                AND StudentId IS NULL";

            using (var command = new SqlCommand(userQuery, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    StudentUsers.Add(new ApplicationUser
                    {
                        UserID = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2),
                        Role = reader.GetString(3)
                    });
                }
            }

            string studentQuery = @"
                SELECT s.StudentId, s.StudentName,
                       s.RollNumber
                FROM Students s
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM Users u
                    WHERE u.StudentId = s.StudentId
                )";

            using (var command = new SqlCommand(studentQuery, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    Students.Add(new Student
                    {
                        StudentId = reader.GetInt32(0),
                        StudentName = reader.GetString(1),
                        RollNumber = reader.GetString(2)
                    });
                }
            }
        }
    }
}
