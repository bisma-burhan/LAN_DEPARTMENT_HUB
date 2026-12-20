
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace LAN_Department_Hub.Pages.Assignments
{
    [Authorize(Roles = "Teacher")]
    public class EditModel : PageModel
    {
        private readonly AssignmentRepository _repository;

        public EditModel(AssignmentRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Assignment AssignmentData { get; set; } = new();

        private int GetTeacherId()
        {
            string? value = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(value, out int teacherId)
                ? teacherId : 0;
        }

        // LOAD ASSIGNMENT
        public async Task<IActionResult> OnGetAsync(int id)
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            var assignment =
                await _repository.GetByIdAndTeacherIdAsync(id, teacherId);

            if (assignment == null)
                return NotFound();

            AssignmentData = assignment;

            return Page();
        }

        // UPDATE ASSIGNMENT
        public async Task<IActionResult> OnPostAsync(int id)
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            var existingAssignment =
                await _repository.GetByIdAndTeacherIdAsync(id, teacherId);

            if (existingAssignment == null)
                return NotFound();

            if (AssignmentData.DueDate < AssignmentData.AssignedDate)
            {
                ModelState.AddModelError(
                    "AssignmentData.DueDate",
                    "Due date cannot be earlier than assigned date.");
            }

            if (AssignmentData.TotalMarks <= 0)
            {
                ModelState.AddModelError(
                    "AssignmentData.TotalMarks",
                    "Total marks must be greater than zero.");
            }

            if (!ModelState.IsValid)
            {
                AssignmentData.AssignmentId = id;
                return Page();
            }

            AssignmentData.AssignmentId = id;

            bool result = await _repository.UpdateAsync(
                AssignmentData, teacherId);

            if (result)
                return RedirectToPage("/Assignments/Index");

            ModelState.AddModelError(
                string.Empty, "Unable to update assignment.");

            return Page();
        }
    }
}
