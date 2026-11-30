
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Programs
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ProgramRepository _programRepository;
        private readonly DepartmentRepository _departmentRepository;

        public IndexModel(
            ProgramRepository programRepository,
            DepartmentRepository departmentRepository)
        {
            _programRepository = programRepository;
            _departmentRepository = departmentRepository;
        }

        public List<AcademicProgram> Programs { get; set; }
            = new List<AcademicProgram>();

        public List<SelectListItem> DepartmentList { get; set; }
            = new List<SelectListItem>();

        [BindProperty]
        public AcademicProgram NewProgram { get; set; }
            = new AcademicProgram();

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }
            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            bool result = await _programRepository.AddAsync(NewProgram);

            if (result)
            {
                return RedirectToPage("/Programs/Index");
            }

            ModelState.AddModelError(
                string.Empty, "Unable to save the program.");

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            var departments = await _departmentRepository.GetAllAsync();

            DepartmentList = departments
                .Where(d => d.IsActive)
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.DepartmentName
                }).ToList();

            Programs = await _programRepository.GetAllAsync();
        }
    }
}
