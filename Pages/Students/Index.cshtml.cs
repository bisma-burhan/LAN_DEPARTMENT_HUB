
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;

namespace LAN_Department_Hub.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly StudentService _studentService;

        // CONSTRUCTOR: Inject StudentService
        public IndexModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        // STORE ALL STUDENTS
        public List<Student> Students { get; set; } = new List<Student>();

        // GET ALL STUDENTS
        public async Task OnGetAsync()
        {
            Students = await _studentService.GetAllAsync();
        }

        // DELETE STUDENT
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            bool result = await _studentService.DeleteAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Student deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Student could not be deleted. This student may have existing enrollments.";
            }

            return RedirectToPage("Index");
        }
    }
}
