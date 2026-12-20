
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Students
{
    [Authorize(Roles = "Student")]
    public class MyEnrollmentsModel : PageModel
    {
        private readonly EnrollmentService _enrollmentService;

        public MyEnrollmentsModel(EnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        public List<Enrollment> Enrollments { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Get logged-in student's ID from authentication claim
            string? studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (!int.TryParse(studentIdClaim, out int studentId) ||
                studentId <= 0)
            {
                return;
            }

            // Load only this student's enrollments
            Enrollments = await _enrollmentService
                .GetByStudentIdAsync(studentId);
        }
    }
}
