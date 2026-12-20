
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly StudentService _studentService;

        public EditModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public Student Student { get; set; } = new Student();

        // LOAD STUDENT DETAILS
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var student = await _studentService.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            Student = student;

            return Page();
        }

        // UPDATE STUDENT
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

            bool result = await _studentService.UpdateAsync(Student);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Student updated successfully!";

                return RedirectToPage("Index");
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to update student. Please check the information."
            );

            return Page();
        }
    }
}
