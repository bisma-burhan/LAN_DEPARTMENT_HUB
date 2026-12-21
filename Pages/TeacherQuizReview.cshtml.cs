
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherQuizReviewModel : PageModel
    {
        private readonly QuizRepository _quizRepository;

        public TeacherQuizReviewModel(QuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public int AttemptId { get; set; }

        public string QuizTitle { get; set; } = string.Empty;

        public List<QuizReviewQuestion> Questions { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int attemptId)
        {
            string? teacherId = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherId, out int parsedTeacherId))
                return RedirectToPage("/Login");

            if (attemptId <= 0)
                return NotFound();

            AttemptId = attemptId;

            var review = await _quizRepository.GetTeacherQuizReviewAsync(
                attemptId,
                parsedTeacherId
            );

            if (review == null)
                return NotFound();

            QuizTitle = review.Value.QuizTitle;
            Questions = review.Value.Questions;

            return Page();
        }
    }
}
