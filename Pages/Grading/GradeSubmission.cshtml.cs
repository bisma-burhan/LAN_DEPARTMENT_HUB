
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Grading
{
    [Authorize(Roles = "Teacher")]
    public class GradeSubmissionModel : PageModel
    {
        private readonly GradeRepository _gradeRepository;

        public GradeSubmissionModel(GradeRepository gradeRepository)
        {
            _gradeRepository = gradeRepository;
        }

        public Submission? Submission { get; set; }

        [BindProperty]
        public decimal MarksObtained { get; set; }

        [BindProperty]
        public string? Feedback { get; set; }

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            string? teacherIdValue =
                User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId))
                return Forbid();

            Submission = await _gradeRepository
                .GetSubmissionForGradingAsync(id, teacherId);

            if (Submission == null)
                return NotFound();

            if (Submission.MarksObtained.HasValue)
            {
                MarksObtained = Submission.MarksObtained.Value;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            string? teacherIdValue =
                User.FindFirst("TeacherId")?.Value;

            if (!int.TryParse(teacherIdValue, out int teacherId))
                return Forbid();

            Submission = await _gradeRepository
                .GetSubmissionForGradingAsync(id, teacherId);

            if (Submission == null)
                return NotFound();

            if (MarksObtained < 0 ||
                MarksObtained > Submission.TotalMarks)
            {
                ErrorMessage =
                    $"Marks must be between 0 and {Submission.TotalMarks}.";

                return Page();
            }

            bool saved = await _gradeRepository.SaveGradeAsync(
                id,
                teacherId,
                MarksObtained,
                Feedback
            );

            if (!saved)
            {
                ErrorMessage = "Unable to save grade. Please try again.";
                return Page();
            }

            TempData["SuccessMessage"] =
                "Grade saved successfully!";

            return RedirectToPage("/Grading/Index");
        }
    }
}
