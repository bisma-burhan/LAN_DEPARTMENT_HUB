
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherQuizResultsModel : PageModel
    {
        private readonly QuizRepository _quizRepository;

        public TeacherQuizResultsModel(QuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public List<StudentQuizResult> Results { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            string? teacherId = User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherId, out int parsedTeacherId))
                return RedirectToPage("/Login");

            Results = await _quizRepository
                .GetTeacherQuizResultsAsync(parsedTeacherId);

            return Page();
        }
    }
}
