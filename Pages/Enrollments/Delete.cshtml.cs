
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Enrollments
{
    public class DeleteModel : PageModel
    {
        private readonly EnrollmentRepository _enrollmentRepository;

        public DeleteModel(EnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public Enrollment? Enrollment { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Enrollment = await _enrollmentRepository.GetByIdAsync(id);

            if (Enrollment == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            bool deleted = await _enrollmentRepository.DeleteAsync(id);

            if (!deleted)
            {
                TempData["ErrorMessage"] =
                    "Enrollment could not be deleted.";

                return RedirectToPage("/Enrollments/Index");
            }

            TempData["SuccessMessage"] =
                "Enrollment deleted successfully!";

            return RedirectToPage("/Enrollments/Index");
        }
    }
}
