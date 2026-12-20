
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Enrollments
{
    public class CreateModel : PageModel
    {
        private readonly EnrollmentService _enrollmentService;
        private readonly StudentService _studentService;
        private readonly CourseService _courseService;

        public CreateModel(
            EnrollmentService enrollmentService,
            StudentService studentService,
            CourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _courseService = courseService;
        }

        [BindProperty]
        public Enrollment Enrollment { get; set; } = new Enrollment();

        public List<Student> Students { get; set; } = new List<Student>();

        public List<Course> Courses { get; set; } = new List<Course>();

        // LOAD STUDENTS AND COURSES
        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        // ADD NEW ENROLLMENT
        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _enrollmentService.AddAsync(Enrollment);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Enrollment added successfully!";

                return RedirectToPage("Index");
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to add enrollment. Check the selected student and course. The student may already be enrolled in this course."
            );

            await LoadDataAsync();

            return Page();
        }

        // LOAD DROPDOWN DATA
        private async Task LoadDataAsync()
        {
            Students = await _studentService.GetAllAsync();
            Courses = await _courseService.GetAllAsync();
        }
    }
}
