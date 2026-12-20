
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeacherModel = LAN_Department_Hub.MODELS.Teacher;

namespace LAN_Department_Hub.Pages.Teacher
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly TeacherService _teacherService;

        public CreateModel(TeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [BindProperty]
        public TeacherModel Teacher { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Teacher.EmployeeNumber))
            {
                ModelState.AddModelError(
                    "Teacher.EmployeeNumber",
                    "Employee Number is required.");
            }

            if (string.IsNullOrWhiteSpace(Teacher.TeacherName))
            {
                ModelState.AddModelError(
                    "Teacher.TeacherName",
                    "Teacher Name is required.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                bool result = await _teacherService.AddAsync(Teacher);

                if (result)
                {
                    TempData["SuccessMessage"] =
                        "Teacher added successfully!";

                    return RedirectToPage("Index");
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Teacher could not be added.");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                ModelState.AddModelError(
                    "Teacher.EmployeeNumber",
                    "This Employee Number already exists.");
            }

            return Page();
        }
    }
}
