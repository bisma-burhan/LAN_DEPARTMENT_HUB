
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Departments
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly DepartmentRepository _departmentRepository;

        public EditModel(DepartmentRepository departmentRepository)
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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool result = await _departmentRepository.UpdateAsync(Department);

            if (result)
            {
                return RedirectToPage("/Departments/Index");
            }

            ModelState.AddModelError(
                string.Empty, "Unable to update department.");

            return Page();
        }
    }
}

