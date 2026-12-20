
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace LAN_Department_Hub.Pages.LabTasks
{
    [Authorize(Roles = "Teacher")]
    public class IndexModel : PageModel
    {
        private readonly LabTaskRepository _labTaskRepository;

        public IndexModel(LabTaskRepository labTaskRepository)
        {
            _labTaskRepository = labTaskRepository;
        }

        public List<LabTask> LabTasks { get; set; } = new();

        public async Task OnGetAsync()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (int.TryParse(teacherIdValue, out int teacherId))
            {
                LabTasks = await _labTaskRepository.GetByTeacherIdAsync(teacherId);
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId))
                return Forbid();

            bool result = await _labTaskRepository.DeleteAsync(id, teacherId);

            if (!result)
                return NotFound();

            return RedirectToPage("/LabTasks/Index");
        }

    }
}
