
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Courses
{
    public class CreateModel : PageModel
    {
        private readonly CourseService _courseService;

        public CreateModel(CourseService courseService)
        {
            _courseService = courseService;
        }

        [BindProperty]
        public Course Course { get; set; } = new Course();

        public void OnGet()
        {
        }

        // ADD NEW COURSE
        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _courseService.AddAsync(Course);

            if (result)
            {
                TempData["SuccessMessage"] = "Course added successfully!";
                return RedirectToPage("Index");
            }

            ModelState.AddModelError(
                string.Empty,
                "Please enter valid course information."
            );

            return Page();
        }
    }
}

