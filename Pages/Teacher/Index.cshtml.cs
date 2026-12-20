
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeacherModel = LAN_Department_Hub.MODELS.Teacher;

namespace LAN_Department_Hub.Pages.Teacher
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly TeacherService _teacherService;

        public IndexModel(TeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public List<TeacherModel> Teachers { get; set; } = new();

        public async Task OnGetAsync()
        {
            Teachers = await _teacherService.GetAllAsync();
        }
    }
}
