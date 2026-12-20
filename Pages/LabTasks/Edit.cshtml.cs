
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.LabTasks
{
    [Authorize(Roles = "Teacher")]
    public class EditModel : PageModel
    {
        private readonly LabTaskRepository _labTaskRepository;
        private readonly TeacherCourseService _teacherCourseService;

        public EditModel(
            LabTaskRepository labTaskRepository,
            TeacherCourseService teacherCourseService)
        {
            _labTaskRepository = labTaskRepository;
            _teacherCourseService = teacherCourseService;
        }

        public List<TeacherCourse> AssignedCourses { get; set; } = new();

        [BindProperty]
        public LabTask LabTaskData { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            LabTask? labTask =
                await _labTaskRepository.GetByIdAndTeacherIdAsync(id, teacherId);

            if (labTask == null)
                return NotFound();

            LabTaskData = labTask;

            await LoadCoursesAsync(teacherId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            await LoadCoursesAsync(teacherId);

            LabTask? existingTask =
                await _labTaskRepository.GetByIdAndTeacherIdAsync(id, teacherId);

            if (existingTask == null)
                return NotFound();

            if (LabTaskData.DueDate.Date < LabTaskData.AssignedDate.Date)
            {
                ModelState.AddModelError(
                    "LabTaskData.DueDate",
                    "Due date cannot be before assigned date.");
            }

            if (LabTaskData.TotalMarks <= 0)
            {
                ModelState.AddModelError(
                    "LabTaskData.TotalMarks",
                    "Total marks must be greater than zero.");
            }

            if (!AssignedCourses.Any(c =>
                c.TeacherCourseId == LabTaskData.TeacherCourseId))
            {
                ModelState.AddModelError(
                    "LabTaskData.TeacherCourseId",
                    "Please select a valid assigned course.");
            }

            if (!ModelState.IsValid)
                return Page();

            LabTaskData.LabTaskId = id;

            bool result = await _labTaskRepository.UpdateAsync(
                LabTaskData, teacherId);

            if (result)
                return RedirectToPage("/LabTasks/Index");

            ModelState.AddModelError(string.Empty, "Unable to update lab task.");

            return Page();
        }

        private int GetTeacherId()
        {
            string? value = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(value, out int teacherId)
                ? teacherId
                : 0;
        }

        private async Task LoadCoursesAsync(int teacherId)
        {
            AssignedCourses =
                await _teacherCourseService.GetByTeacherIdAsync(teacherId);
        }
    }
}
