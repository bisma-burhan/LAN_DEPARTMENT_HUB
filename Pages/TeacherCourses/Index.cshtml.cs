
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeacherCourseModel = LAN_Department_Hub.MODELS.TeacherCourse;

namespace LAN_Department_Hub.Pages.TeacherCourses
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly TeacherCourseService _teacherCourseService;
        private readonly TeacherService _teacherService;
        private readonly BatchCourseService _batchCourseService;

        public IndexModel(
            TeacherCourseService teacherCourseService,
            TeacherService teacherService,
            BatchCourseService batchCourseService)
        {
            _teacherCourseService = teacherCourseService;
            _teacherService = teacherService;
            _batchCourseService = batchCourseService;
        }

        public List<TeacherCourseModel> Assignments { get; set; } = new();

        public List<LAN_Department_Hub.MODELS.Teacher> Teachers { get; set; } = new();

        public List<LAN_Department_Hub.MODELS.BatchCourse> BatchCourses { get; set; } = new();

        [BindProperty]
        public TeacherCourseModel Assignment { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAssignAsync()
        {
            if (Assignment.TeacherId <= 0 ||
                Assignment.BatchCourseId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Please select a teacher and course.");
                await LoadDataAsync();
                return Page();
            }

            try
            {
                bool result = await _teacherCourseService.AddAsync(Assignment);

                if (result)
                {
                    TempData["SuccessMessage"] = "Course assigned to teacher successfully!";
                    return RedirectToPage();
                }

                ModelState.AddModelError(string.Empty, "Assignment could not be completed.");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                ModelState.AddModelError(string.Empty, "This course is already assigned to this teacher.");
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _teacherCourseService.DeleteAsync(id);

            TempData["SuccessMessage"] = "Assignment deleted successfully!";

            return RedirectToPage();
        }

        private async Task LoadDataAsync()
        {
            Assignments = await _teacherCourseService.GetAllAsync();
            Teachers = await _teacherService.GetAllAsync();
            BatchCourses = await _batchCourseService.GetAllAsync();
        }
    }
}
