
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherQuizQuestionsModel : PageModel
    {
        private readonly QuizRepository _quizRepository;

        public TeacherQuizQuestionsModel(QuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public Quiz? CurrentQuiz { get; set; }

        public List<QuizQuestion> Questions { get; set; } = new();

        [BindProperty]
        public QuizQuestion NewQuestion { get; set; } = new();

        private int GetTeacherId()
        {
            string? teacherId = User.FindFirst("TeacherId")?.Value;

            if (string.IsNullOrEmpty(teacherId))
                throw new Exception("Teacher ID not found.");

            return int.Parse(teacherId);
        }

        public async Task<IActionResult> OnGetAsync(int quizId)
        {
            int teacherId = GetTeacherId();

            await LoadPageDataAsync(quizId, teacherId);

            if (CurrentQuiz == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAddQuestionAsync(int quizId)
        {
            int teacherId = GetTeacherId();

            try
            {
                CurrentQuiz = await _quizRepository.GetQuizByIdAsync(
                    quizId, teacherId);

                if (CurrentQuiz == null)
                    return NotFound();

                if (string.IsNullOrWhiteSpace(NewQuestion.QuestionText) ||
                    NewQuestion.Marks <= 0)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Please enter a question and valid marks.");

                    await LoadPageDataAsync(quizId, teacherId);
                    return Page();
                }

                NewQuestion.QuizId = quizId;

                await _quizRepository.AddQuestionAsync(
                    NewQuestion, teacherId);

                TempData["SuccessMessage"] =
                    "Question added successfully!";

                return RedirectToPage(new { quizId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadPageDataAsync(quizId, teacherId);

                return Page();
            }
        }

        private async Task LoadPageDataAsync(int quizId, int teacherId)
        {
            CurrentQuiz = await _quizRepository.GetQuizByIdAsync(
                quizId, teacherId);

            if (CurrentQuiz != null)
            {
                Questions = await _quizRepository.GetQuestionsByQuizIdAsync(
                    quizId, teacherId);
            }
        }
    }
}
