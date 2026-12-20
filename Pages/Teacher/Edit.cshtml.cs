
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeacherModel = LAN_Department_Hub.MODELS.Teacher;

namespace LAN_Department_Hub.Pages.Teacher
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly TeacherService _teacherService;

        public EditModel(TeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [BindProperty]
        public TeacherModel Teacher { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var teachers = await _teacherService.GetAllAsync();

            var teacher = teachers.FirstOrDefault(t => t.TeacherId == id);

            if (teacher == null)
            {
                return NotFound();
            }

            Teacher = teacher;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _teacherService.UpdateAsync(Teacher);

            TempData["SuccessMessage"] = "Teacher updated successfully!";

            return RedirectToPage("Index");
        }
    }
}
