
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Programs
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ProgramRepository _programRepository;
        private readonly DepartmentRepository _departmentRepository;

        public EditModel(
            ProgramRepository programRepository,
            DepartmentRepository departmentRepository)
        {
            _programRepository = programRepository;
            _departmentRepository = departmentRepository;
        }

        [BindProperty]
        public AcademicProgram Program { get; set; } = new AcademicProgram();

        public List<SelectListItem> DepartmentList { get; set; }
            = new List<SelectListItem>();

        private async Task LoadDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetAllAsync();

            DepartmentList = departments.Select(d => new SelectListItem
            {
                Value = d.DepartmentId.ToString(),
                Text = d.DepartmentName
            }).ToList();
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var programs = await _programRepository.GetAllAsync();

            Program = programs.FirstOrDefault(
                p => p.ProgramId == id);

            if (Program == null)
            {
                return NotFound();
            }

            await LoadDepartmentsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync();
                return Page();
            }

            bool result = await _programRepository.UpdateAsync(Program);

            if (result)
            {
                return RedirectToPage("/Programs/Index");
            }

            await LoadDepartmentsAsync();

            ModelState.AddModelError(
                string.Empty, "Unable to update program.");

            return Page();
        }
    }
}
