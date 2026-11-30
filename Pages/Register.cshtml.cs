
using LAN_Department_Hub.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Admin")]
    public class RegisterModel : PageModel
    {
        private readonly UserService _userService;

        public RegisterModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string FullName { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public string Role { get; set; } = "";

        public string Message { get; set; } = "";

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                (Role != "Teacher" && Role != "Student"))
            {
                Message = "Please enter all fields correctly.";
                return Page();
            }

            try
            {
                bool result = await _userService.RegisterUserAsync(
                    FullName, Email, Password, Role);

                Message = result
                    ? "User registered successfully!"
                    : "Registration failed.";
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                Message = "This email is already registered.";
            }
            catch (Exception)
            {
                Message = "Something went wrong. Please try again.";
            }

            return Page();
        }
    }
}

