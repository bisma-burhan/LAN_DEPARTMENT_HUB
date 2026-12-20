
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace LAN_Department_Hub.Pages.LabTasks
{
    [Authorize(Roles = "Teacher")]
    public class CreateModel : PageModel
    {
        private readonly LabTaskRepository _labTaskRepository;
        private readonly TeacherCourseService _teacherCourseService;

        public CreateModel(
            LabTaskRepository labTaskRepository,
            TeacherCourseService teacherCourseService)
        {
            _labTaskRepository = labTaskRepository;
            _teacherCourseService = teacherCourseService;
        }

        public List<TeacherCourse> AssignedCourses { get; set; } = new();

        [BindProperty]
        public LabTask NewLabTask { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadCoursesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId))
                return Forbid();

            await LoadCoursesAsync();

            bool courseBelongsToTeacher = AssignedCourses.Any(
                c => c.TeacherCourseId == NewLabTask.TeacherCourseId);

            if (!courseBelongsToTeacher)
            {
                ModelState.AddModelError(
                    "NewLabTask.TeacherCourseId",
                    "Please select a valid assigned course.");
            }

            if (NewLabTask.DueDate.Date < NewLabTask.AssignedDate.Date)
            {
                ModelState.AddModelError(
                    "NewLabTask.DueDate",
                    "Due date cannot be before assigned date.");
            }

            if (NewLabTask.TotalMarks <= 0)
            {
                ModelState.AddModelError(
                    "NewLabTask.TotalMarks",
                    "Total marks must be greater than zero.");
            }

            if (!ModelState.IsValid)
                return Page();

            bool result = await _labTaskRepository.AddAsync(NewLabTask);

            if (result)
                return RedirectToPage("/LabTasks/Index");

            ModelState.AddModelError(string.Empty, "Unable to save lab task.");
            return Page();
        }

        private async Task LoadCoursesAsync()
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
