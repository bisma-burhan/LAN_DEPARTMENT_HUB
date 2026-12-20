
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using LAN_Department_Hub.DATA;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace LAN_Department_Hub.Pages.Assignments
{
    [Authorize(Roles = "Teacher")]
    public class CreateModel : PageModel
    {
        private readonly TeacherCourseService _teacherCourseService;
        private readonly AssignmentRepository _assignmentRepository;

        public CreateModel(
            TeacherCourseService teacherCourseService,
            AssignmentRepository assignmentRepository)
        {
            _teacherCourseService = teacherCourseService;
            _assignmentRepository = assignmentRepository;
        }

        public List<TeacherCourse> AssignedCourses { get; set; } = new();

        [BindProperty]
        public Assignment NewAssignment { get; set; } = new();

        private int GetTeacherId()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(teacherIdValue, out int teacherId)
                ? teacherId
                : 0;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            AssignedCourses =
                await _teacherCourseService.GetByTeacherIdAsync(teacherId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            AssignedCourses =
                await _teacherCourseService.GetByTeacherIdAsync(teacherId);

            bool courseBelongsToTeacher = AssignedCourses.Any(
                c => c.TeacherCourseId == NewAssignment.TeacherCourseId);

            if (!courseBelongsToTeacher)
            {
                ModelState.AddModelError(
                    "NewAssignment.TeacherCourseId",
                    "Please select one of your assigned courses.");
            }

            if (NewAssignment.DueDate < NewAssignment.AssignedDate)
            {
                ModelState.AddModelError(
                    "NewAssignment.DueDate",
                    "Due date cannot be earlier than assigned date.");
            }

            if (NewAssignment.TotalMarks <= 0)
            {
                ModelState.AddModelError(
                    "NewAssignment.TotalMarks",
                    "Total marks must be greater than zero.");
            }

            if (!ModelState.IsValid)
                return Page();

            bool result = await _assignmentRepository.AddAsync(NewAssignment);

            if (result)
                return RedirectToPage("/Assignments/Index");

            ModelState.AddModelError(string.Empty, "Could not save assignment.");

            return Page();
        }
    }
}
