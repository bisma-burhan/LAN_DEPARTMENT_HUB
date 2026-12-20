
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Grading
{
    [Authorize(Roles = "Teacher")]
    public class IndexModel : PageModel
    {
        private readonly SubmissionRepository _submissionRepository;

        public IndexModel(SubmissionRepository submissionRepository)
        {
            _submissionRepository = submissionRepository;
        }

        public List<Submission> Submissions { get; set; } = new();

        public async Task OnGetAsync()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            if (int.TryParse(teacherIdValue, out int teacherId))
            {
                Submissions =
                    await _submissionRepository.GetByTeacherIdAsync(teacherId);
            }
        }
    }
}
