using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentTakeQuizModel : PageModel
    {
        private readonly StudentQuizRepository _quizRepository;

        public StudentTakeQuizModel(StudentQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public Quiz? CurrentQuiz { get; set; }

        public QuizAttempt? CurrentAttempt { get; set; }

        public List<QuizQuestion> Questions { get; set; } = new();

        public Dictionary<int, List<QuizOption>> QuestionOptions { get; set; } = new();

        [BindProperty]
        public Dictionary<int, int> SelectedOptions { get; set; } = new();

        [BindProperty]
        public int AttemptId { get; set; }

        private int GetStudentId()
        {
            string? studentId = User.FindFirst("StudentId")?.Value;

            if (string.IsNullOrEmpty(studentId))
                throw new Exception("Student ID not found.");

            return int.Parse(studentId);
        }

        // Load quiz for student
        public async Task<IActionResult> OnGetAsync(int quizId)
        {
            int studentId = GetStudentId();

            CurrentQuiz = await _quizRepository
                .GetQuizForStudentAsync(quizId, studentId);

            if (CurrentQuiz == null)
                return NotFound();

            Questions = await _quizRepository
                .GetStudentQuizQuestionsAsync(quizId, studentId);

            if (Questions.Count == 0)
                return NotFound();

            CurrentAttempt = await _quizRepository
                .StartOrGetAttemptAsync(quizId, studentId);

            if (CurrentAttempt == null)
                return RedirectToPage("/StudentQuizzes");

            AttemptId = CurrentAttempt.AttemptId;

            foreach (var question in Questions)
            {
                QuestionOptions[question.QuestionId] =
                    await _quizRepository.GetStudentQuestionOptionsAsync(
                        question.QuestionId, quizId, studentId);
            }

            return Page();
        }

        // Submit quiz
        public async Task<IActionResult> OnPostSubmitAsync(int quizId)
        {
            int studentId = GetStudentId();

            try
            {
                bool submitted = await _quizRepository.SubmitQuizAsync(
                    AttemptId,
                    studentId,
                    SelectedOptions
                );

                if (!submitted)
                {
                    TempData["QuizMessage"] =
                        "Quiz time has expired or this quiz has already been submitted.";

                    return RedirectToPage("/StudentQuizzes");
                }

                TempData["QuizMessage"] =
                    "Your quiz has been submitted successfully!";

                return RedirectToPage("/StudentQuizzes");
            }
            catch (Exception)
            {
                TempData["QuizMessage"] =
                    "Unable to submit quiz. Please contact your teacher.";

                return RedirectToPage("/StudentQuizzes");
            }
        }



        // Automatic timeout submission
        public async Task<IActionResult> OnPostTimeoutAsync(int quizId)
        {
            int studentId = GetStudentId();

            try
            {
                bool submitted = await _quizRepository.SubmitQuizAsync(
                    AttemptId,
                    studentId,
                    SelectedOptions,
                    true
                );

                if (!submitted)
                {
                    TempData["QuizMessage"] =
                        "Quiz has already been submitted or timeout is not valid.";

                    return RedirectToPage("/StudentQuizzes");
                }

                TempData["QuizMessage"] =
                    "Time is over! Your quiz has been submitted automatically.";

                return RedirectToPage("/StudentQuizzes");
            }
            catch (Exception)
            {
                TempData["QuizMessage"] =
                    "Unable to submit quiz automatically. Please contact your teacher.";

                return RedirectToPage("/StudentQuizzes");
            }
        }
    }
}