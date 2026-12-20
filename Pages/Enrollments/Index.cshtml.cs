
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Enrollments
{
    public class IndexModel : PageModel
    {
        private readonly EnrollmentService _enrollmentService;

        public IndexModel(EnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        public List<Enrollment> Enrollments { get; set; } =
            new List<Enrollment>();

        // GET ALL ENROLLMENTS
        public async Task OnGetAsync()
        {
            Enrollments = await _enrollmentService.GetAllAsync();
        }

        // DELETE ENROLLMENT
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            bool result = await _enrollmentService.DeleteAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "Enrollment deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Unable to delete enrollment.";
            }

            return RedirectToPage("Index");
        }
    }
}
