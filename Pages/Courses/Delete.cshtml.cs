
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Courses
{
    public class DeleteModel : PageModel
    {
        private readonly CourseRepository _courseRepository;

        public DeleteModel(CourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public Course? Course { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Course = await _courseRepository.GetByIdAsync(id);

            if (Course == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            bool deleted = await _courseRepository.DeleteAsync(id);

            if (!deleted)
            {
                TempData["ErrorMessage"] =
                    "Course could not be deleted. Students may already be enrolled in this course.";

                return RedirectToPage("/Courses/Index");
            }

            TempData["SuccessMessage"] = "Course deleted successfully!";

            return RedirectToPage("/Courses/Index");
        }
    }
}
