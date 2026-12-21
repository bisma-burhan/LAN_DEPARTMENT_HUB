
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherQuizzesModel : PageModel
    {
        private readonly QuizRepository _quizRepository;
        private readonly TeacherCourseRepository _teacherCourseRepository;

        public TeacherQuizzesModel(
            QuizRepository quizRepository,
            TeacherCourseRepository teacherCourseRepository)
        {
            _quizRepository = quizRepository;
            _teacherCourseRepository = teacherCourseRepository;
        }

        public List<Quiz> Quizzes { get; set; } = new();

        public List<TeacherCourse> TeacherCourses { get; set; } = new();

        [BindProperty]
        public Quiz NewQuiz { get; set; } = new();

        private int GetTeacherId()
        {
            string? teacherId = User.FindFirst("TeacherId")?.Value;

            if (string.IsNullOrEmpty(teacherId))
            {
                throw new Exception("Teacher ID not found.");
            }

            return int.Parse(teacherId);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int teacherId = GetTeacherId();

            await LoadPageDataAsync(teacherId);

            return Page();
        }

        public async Task<IActionResult> OnPostCreateQuizAsync()
        {
            int teacherId = GetTeacherId();

            if (!ModelState.IsValid)
            {
                await LoadPageDataAsync(teacherId);
                return Page();
            }

            try
            {
                await _quizRepository.CreateQuizAsync(
                    NewQuiz,
                    teacherId
                );

                TempData["SuccessMessage"] =
                    "Quiz created successfully!";

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message
                );

                await LoadPageDataAsync(teacherId);

                return Page();
            }
        }

        private async Task LoadPageDataAsync(int teacherId)
        {
            TeacherCourses =
                await _teacherCourseRepository.GetByTeacherIdAsync(
                    teacherId
                );

            Quizzes =
                await _quizRepository.GetQuizzesByTeacherIdAsync(
                    teacherId
                );
        }
    }
}
