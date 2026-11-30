
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Departments
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly DepartmentRepository _departmentRepository;

        public DeleteModel(DepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        [BindProperty]
        public Department Department { get; set; } = new Department();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var departments = await _departmentRepository.GetAllAsync();

            Department = departments.FirstOrDefault(
                d => d.DepartmentId == id);

            if (Department == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _departmentRepository.DeleteAsync(
                Department.DepartmentId);

            if (result)
            {
                return RedirectToPage("/Departments/Index");
            }

            TempData["DeleteMessage"] =
                "This department cannot be deleted because it has programs linked to it, or it no longer exists.";

            return RedirectToPage("/Departments/Index");
        }
    }
}

