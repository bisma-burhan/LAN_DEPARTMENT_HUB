
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.TeacherCourseStudents
{
    [Authorize(Roles = "Teacher")]
    public class IndexModel : PageModel
    {
        private readonly TeacherCourseService _teacherCourseService;

        public IndexModel(TeacherCourseService teacherCourseService)
        {
            _teacherCourseService = teacherCourseService;
        }

        public List<Student> Students { get; set; } = new();

        public int TeacherCourseId { get; set; }

        public async Task<IActionResult> OnGetAsync(int teacherCourseId)
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId))
            {
                return Forbid();
            }

            if (teacherCourseId <= 0)
            {
                return NotFound();
            }

            TeacherCourseId = teacherCourseId;

            Students = await _teacherCourseService
                .GetStudentsForAssignmentAsync(teacherCourseId, teacherId);

            return Page();
        }
    }
}
