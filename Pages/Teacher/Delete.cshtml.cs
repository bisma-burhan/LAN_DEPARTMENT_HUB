
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Teacher
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly TeacherRepository _teacherRepository;

        public DeleteModel(TeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public LAN_Department_Hub.MODELS.Teacher? TeacherData { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            TeacherData = await _teacherRepository.GetByIdAsync(id);

            if (TeacherData == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            bool deleted = await _teacherRepository.DeleteAsync(id);

            if (!deleted)
            {
                TeacherData = await _teacherRepository.GetByIdAsync(id);

                if (TeacherData == null)
                {
                    return NotFound();
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Teacher could not be deleted."
                );

                return Page();
            }

            TempData["SuccessMessage"] = "Teacher deleted successfully!";

            return RedirectToPage("Index");
        }
    }
}
