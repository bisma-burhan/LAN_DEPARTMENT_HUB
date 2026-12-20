
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Enrollments
{
    public class EditModel : PageModel
    {
        private readonly EnrollmentService _enrollmentService;
        private readonly StudentService _studentService;
        private readonly CourseService _courseService;

        public EditModel(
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

        // LOAD ENROLLMENT FOR EDITING
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(id);

            if (enrollment == null)
                return NotFound();

            Enrollment = enrollment;

            await LoadDataAsync();

            return Page();
        }

        // UPDATE ENROLLMENT
        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _enrollmentService.UpdateAsync(Enrollment);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Enrollment updated successfully!";

                return RedirectToPage("Index");
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to update enrollment. Please check your information."
            );

            await LoadDataAsync();

            return Page();
        }

        private async Task LoadDataAsync()
        {
            Students = await _studentService.GetAllAsync();
            Courses = await _courseService.GetAllAsync();
        }
    }
}
