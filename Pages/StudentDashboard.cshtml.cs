
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using System.Security.Claims;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentDashboardModel : PageModel
    {
        private readonly StudentRepository _studentRepository;

        public StudentDashboardModel(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public Student? StudentInfo { get; set; }

        public async Task OnGetAsync()
        {
            // Get StudentId from login claims
            string? studentIdValue =
                User.FindFirst("StudentId")?.Value;

            if (int.TryParse(studentIdValue, out int studentId))
            {
                // Retrieve the logged-in student's record
                StudentInfo =
                    await _studentRepository.GetByIdAsync(studentId);
            }
        }
    }
}
