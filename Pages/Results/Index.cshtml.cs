
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Results
{
    [Authorize(Roles = "Student")]
    public class IndexModel : PageModel
    {
        private readonly StudentRepository _studentRepository;

        public IndexModel(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public List<StudentGrade> Grades { get; set; } = new();

        public async Task OnGetAsync()
        {
            string? studentIdValue =
                User.FindFirst("StudentId")?.Value;

            if (int.TryParse(studentIdValue, out int studentId))
            {
                Grades = await _studentRepository
                    .GetGradesByStudentIdAsync(studentId);
            }
        }
    }
}
