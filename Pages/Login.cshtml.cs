
using LAN_Department_Hub.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace LAN_Department_Hub.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserService _userService;

        public LoginModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string Message { get; set; } = "";

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userService.LoginUserAsync(
                Email, Password);

            if (user == null)
            {
                Message = "Invalid email or password.";
                return Page();
            }

            // CHECK STUDENT ACCOUNT LINK
            if (user.Role == "Student" && !user.StudentId.HasValue)
            {
                Message = "Your student account is not linked yet. Please contact the administrator.";
                return Page();
            }

            // CHECK TEACHER ACCOUNT LINK
            if (user.Role == "Teacher" && !user.TeacherId.HasValue)
            {
                Message = "Your teacher account is not linked yet. Please contact the administrator.";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    user.UserID.ToString()),

                new Claim(ClaimTypes.Name, user.FullName),

                new Claim(ClaimTypes.Email, user.Email),

                new Claim(ClaimTypes.Role, user.Role)
            };

            // STORE STUDENT ID IN LOGIN CLAIMS
            if (user.StudentId.HasValue)
            {
                claims.Add(new Claim(
                    "StudentId",
                    user.StudentId.Value.ToString()
                ));
            }

            // STORE TEACHER ID IN LOGIN CLAIMS
            if (user.TeacherId.HasValue)
            {
                claims.Add(new Claim(
                    "TeacherId",
                    user.TeacherId.Value.ToString()
                ));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            if (user.Role == "Admin")
            {
                return RedirectToPage("/AdminDashboard");
            }
            else if (user.Role == "Teacher")
            {
                return RedirectToPage("/TeacherDashboard");
            }
            else if (user.Role == "Student")
            {
                return RedirectToPage("/StudentDashboard");
            }

            return RedirectToPage("/Login");
        }
    }
}
