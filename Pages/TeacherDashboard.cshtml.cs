
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TeacherCourseModel = LAN_Department_Hub.MODELS.TeacherCourse;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherDashboardModel : PageModel
    {
        private readonly TeacherCourseService _teacherCourseService;

        public TeacherDashboardModel(TeacherCourseService teacherCourseService)
        {
            _teacherCourseService = teacherCourseService;
        }

        public List<TeacherCourseModel> AssignedCourses { get; set; } = new();

        public async Task OnGetAsync()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (int.TryParse(teacherIdValue, out int teacherId))
            {
                AssignedCourses =
                    await _teacherCourseService.GetByTeacherIdAsync(teacherId);
            }
        }
    }
}
