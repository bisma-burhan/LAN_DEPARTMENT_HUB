
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentQuizResultsModel : PageModel
    {
        private readonly StudentQuizRepository _quizRepository;

        public StudentQuizResultsModel(StudentQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public List<StudentQuizResult> Results { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            string? studentId = User.FindFirst("StudentId")?.Value;

            if (string.IsNullOrEmpty(studentId) ||
                !int.TryParse(studentId, out int parsedStudentId))
            {
                return RedirectToPage("/Login");
            }

            Results = await _quizRepository.GetStudentQuizResultsAsync(
                parsedStudentId);

            return Page();
        }
    }
}
