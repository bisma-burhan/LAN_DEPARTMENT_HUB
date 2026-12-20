
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Courses
{
    public class EditModel : PageModel
    {
        private readonly CourseService _courseService;

        public EditModel(CourseService courseService)
        {
            _courseService = courseService;
        }

        [BindProperty]
        public Course Course { get; set; } = new Course();

        // GET COURSE FOR EDITING
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var course = await _courseService.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            Course = course;

            return Page();
        }

        // UPDATE COURSE
        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _courseService.UpdateAsync(Course);

            if (result)
            {
                TempData["SuccessMessage"] = "Course updated successfully!";
                return RedirectToPage("Index");
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to update course. Please check the information."
            );

            return Page();
        }
    }
}
