
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.DATA;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace LAN_Department_Hub.Pages.Assignments
{
    [Authorize(Roles = "Teacher")]
    public class IndexModel : PageModel
    {
        private readonly AssignmentRepository _assignmentRepository;

        public IndexModel(AssignmentRepository assignmentRepository)
        {
            _assignmentRepository = assignmentRepository;
        }

        public List<Assignment> Assignments { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId)
                || teacherId <= 0)
            {
                return Forbid();
            }

            Assignments =
                await _assignmentRepository.GetByTeacherIdAsync(teacherId);

            return Page();
        }


        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId)
                || teacherId <= 0)
            {
                return Forbid();
            }

            bool result = await _assignmentRepository.DeleteAsync(
                id, teacherId);

            if (!result)
                return NotFound();

            return RedirectToPage("/Assignments/Index");
        }

    }
}
