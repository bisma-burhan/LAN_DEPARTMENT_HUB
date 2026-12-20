
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly StudentService _studentService;

        public CreateModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public Student Student { get; set; } = new Student();

        public void OnGet()
        {
            Student.CurrentSemester = 1;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Student.CurrentSemester < 1 ||
                Student.CurrentSemester > 8)
            {
                ModelState.AddModelError(
                    "Student.CurrentSemester",
                    "Semester must be between 1 and 8.");
            }

            if (!ModelState.IsValid)
                return Page();

            bool result = await _studentService.AddAsync(Student);

            if (result)
            {
                TempData["SuccessMessage"] = "Student added successfully!";
                return RedirectToPage("Index");
            }

            ModelState.AddModelError(string.Empty,
                "Please enter valid student information.");

            return Page();
        }
    }
}
