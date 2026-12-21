
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminQuizReportsModel : PageModel
    {
        private readonly QuizRepository _quizRepository;

        public AdminQuizReportsModel(QuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public List<StudentQuizResult> Results { get; set; } = new();

        public int TotalAttempts => Results.Count;

        public int TotalStudents =>
            Results.Select(r => r.StudentId).Distinct().Count();

        public int TotalQuizzes =>
            Results.Select(r => r.QuizId).Distinct().Count();

        public decimal AveragePercentage =>
            Results.Count > 0
                ? Math.Round(Results.Average(r => r.Percentage), 2)
                : 0;

        public async Task OnGetAsync()
        {
            Results = await _quizRepository.GetAllQuizResultsAsync();
        }
    }
}
