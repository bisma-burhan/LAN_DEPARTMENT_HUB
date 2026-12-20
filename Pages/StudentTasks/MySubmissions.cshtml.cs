
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.StudentTasks
{
    [Authorize(Roles = "Student")]
    public class MySubmissionsModel : PageModel
    {
        private readonly StudentRepository _studentRepository;

        public MySubmissionsModel(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public List<Submission> Submissions { get; set; } = new();

        public async Task OnGetAsync()
        {
            string? studentIdValue = User.FindFirst("StudentId")?.Value;

            if (int.TryParse(studentIdValue, out int studentId))
            {
                Submissions =
                    await _studentRepository.GetSubmissionsByStudentIdAsync(studentId);
            }
        }
    }
}
