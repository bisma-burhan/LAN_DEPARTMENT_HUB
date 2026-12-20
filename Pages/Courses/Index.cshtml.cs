
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Courses
{
    public class IndexModel : PageModel
    {
        private readonly CourseService _courseService;

        public IndexModel(CourseService courseService)
        {
            _courseService = courseService;
        }

        public List<Course> Courses { get; set; } = new List<Course>();

        // GET ALL COURSES
        public async Task OnGetAsync()
        {
            Courses = await _courseService.GetAllAsync();
        }

        // DELETE COURSE
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            bool result = await _courseService.DeleteAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Course deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Course could not be deleted. This course may have existing enrollments.";
            }

            return RedirectToPage("Index");
        }
    }
}
