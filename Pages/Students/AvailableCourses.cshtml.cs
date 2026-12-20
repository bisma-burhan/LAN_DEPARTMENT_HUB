
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.Pages.Students
{
    [Authorize(Roles = "Student")]
    public class AvailableCoursesModel : PageModel
    {
        private readonly BatchCourseService _batchCourseService;
        private readonly EnrollmentService _enrollmentService;

        public AvailableCoursesModel(
            BatchCourseService batchCourseService,
            EnrollmentService enrollmentService)
        {
            _batchCourseService = batchCourseService;
            _enrollmentService = enrollmentService;
        }

        public List<Course> Courses { get; set; } = new();

        [BindProperty]
        public int CourseId { get; set; }

        public string Message { get; set; } = "";

        // DISPLAY COURSES FOR THE STUDENT'S BATCH AND SEMESTER
        public async Task OnGetAsync()
        {
            await LoadCoursesAsync();
        }

        // ENROLL STUDENT IN A COURSE
        public async Task<IActionResult> OnPostAsync()
        {
            string? studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (!int.TryParse(studentIdClaim, out int studentId) ||
                studentId <= 0)
            {
                Message = "Your account is not linked to a student record.";
                await LoadCoursesAsync();
                return Page();
            }

            // Get only courses assigned to this student's batch and semester
            Courses = await _batchCourseService
                .GetCoursesForStudentAsync(studentId);

            // Verify that the selected course belongs to the available list
            if (!Courses.Any(c => c.CourseId == CourseId))
            {
                Message = "This course is not available for your batch and semester.";
                return Page();
            }

            Enrollment enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = CourseId,
                Status = "Enrolled"
            };

            try
            {
                bool result = await _enrollmentService.AddAsync(enrollment);

                Message = result
                    ? "You have successfully enrolled in this course."
                    : "Enrollment could not be completed.";
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                Message = "You are already enrolled in this course.";
            }

            await LoadCoursesAsync();
            return Page();
        }

        // LOAD COURSES FOR THE LOGGED-IN STUDENT
        private async Task LoadCoursesAsync()
        {
            string? studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (!int.TryParse(studentIdClaim, out int studentId) ||
                studentId <= 0)
            {
                Courses = new List<Course>();
                return;
            }

            Courses = await _batchCourseService
                .GetCoursesForStudentAsync(studentId);
        }
    }
}
