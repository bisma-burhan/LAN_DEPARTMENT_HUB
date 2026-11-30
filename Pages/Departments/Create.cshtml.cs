
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.Departments
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly DepartmentRepository _departmentRepository;

        public CreateModel(DepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        [BindProperty]
        public Department Department { get; set; } = new Department();

        public string? Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool result = await _departmentRepository.AddAsync(Department);

            if (result)
            {
                return RedirectToPage("/Departments/Index");
            }

            Message = "Department could not be added.";
            return Page();
        }
    }
}

