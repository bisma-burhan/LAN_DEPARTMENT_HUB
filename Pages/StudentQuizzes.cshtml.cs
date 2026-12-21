
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentQuizzesModel : PageModel
    {
        private readonly StudentQuizRepository _quizRepository;

        public StudentQuizzesModel(StudentQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public List<Quiz> AvailableQuizzes { get; set; } = new();

        public int CurrentStudentId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            string? studentId = User.FindFirst("StudentId")?.Value;

            if (string.IsNullOrEmpty(studentId))
            {
                return Content("ERROR: StudentId claim not found in login.");
            }

            if (!int.TryParse(studentId, out int parsedStudentId))
            {
                return Content("ERROR: Invalid StudentId: " + studentId);
            }

            CurrentStudentId = parsedStudentId;

            AvailableQuizzes =
                await _quizRepository.GetAvailableQuizzesAsync(CurrentStudentId);

            return Page();
        }
    }
}
