
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherQuestionBankModel : PageModel
    {
        private readonly TeacherQuestionBankRepository _questionRepository;
        private readonly TeacherCourseRepository _teacherCourseRepository;

        public TeacherQuestionBankModel(
            TeacherQuestionBankRepository questionRepository,
            TeacherCourseRepository teacherCourseRepository)
        {
            _questionRepository = questionRepository;
            _teacherCourseRepository = teacherCourseRepository;
        }

        public List<TeacherCourse> AssignedCourses { get; set; } = new();

        public List<TeacherQuestionBank> Questions { get; set; } = new();

        [BindProperty]
        public TeacherQuestionBank NewQuestion { get; set; } = new();

        private int GetTeacherId()
        {
            string? id = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(id, out int teacherId)
                ? teacherId
                : 0;
        }

        // Load teacher courses and questions
        private async Task LoadDataAsync(int teacherId)
        {
            AssignedCourses =
                await _teacherCourseRepository.GetByTeacherIdAsync(teacherId);

            Questions =
                await _questionRepository.GetQuestionsByTeacherAsync(teacherId);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            await LoadDataAsync(teacherId);

            return Page();
        }

        // Add a new question
        public async Task<IActionResult> OnPostAddQuestionAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            await LoadDataAsync(teacherId);

            if (string.IsNullOrWhiteSpace(NewQuestion.QuestionText))
            {
                ModelState.AddModelError(
                    "NewQuestion.QuestionText",
                    "Please enter a question.");
            }

            if (NewQuestion.QuestionText?.Length > 1000)
            {
                ModelState.AddModelError(
                    "NewQuestion.QuestionText",
                    "Question cannot exceed 1000 characters.");
            }

            bool ownsCourse = AssignedCourses.Any(
                c => c.TeacherCourseId == NewQuestion.TeacherCourseId);

            if (!ownsCourse)
            {
                ModelState.AddModelError(
                    "NewQuestion.TeacherCourseId",
                    "Please select one of your assigned courses.");
            }

            string[] allowedDifficulties = { "Easy", "Medium", "Hard" };

            if (!string.IsNullOrWhiteSpace(NewQuestion.DifficultyLevel)
                && !allowedDifficulties.Contains(
                    NewQuestion.DifficultyLevel))
            {
                ModelState.AddModelError(
                    "NewQuestion.DifficultyLevel",
                    "Please select a valid difficulty level.");
            }

            if (!ModelState.IsValid)
                return Page();

            bool success = await _questionRepository.AddQuestionAsync(
                NewQuestion);

            if (!success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Question could not be saved.");

                return Page();
            }

            TempData["SuccessMessage"] =
                "Question added successfully!";

            return RedirectToPage();
        }
    }
}
