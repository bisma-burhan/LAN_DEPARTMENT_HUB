
using LAN_Department_Hub.DATA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentQuizReviewModel : PageModel
    {
        private readonly StudentQuizRepository _quizRepository;

        public StudentQuizReviewModel(StudentQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public int AttemptId { get; set; }

        public string QuizTitle { get; set; } = string.Empty;

        public List<QuizReviewQuestion> Questions { get; set; } = new();


        public async Task<IActionResult> OnGetAsync(int attemptId)
        {
            string? studentId = User.FindFirst("StudentId")?.Value;

            if (!int.TryParse(studentId, out int parsedStudentId))
                return RedirectToPage("/Login");

            if (attemptId <= 0)
                return NotFound();

            AttemptId = attemptId;

            var review = await _quizRepository.GetQuizReviewAsync(
                attemptId,
                parsedStudentId
            );

            if (review == null)
                return NotFound();

            QuizTitle = review.Value.QuizTitle;
            Questions = review.Value.Questions;

            return Page();
        }

    }

    public class QuizReviewQuestion
    {
        public int QuestionId { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public int Marks { get; set; }

        public string SelectedAnswer { get; set; } = "Not Answered";

        public string CorrectAnswer { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public int MarksObtained { get; set; }
    }
}
