
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Programs
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
  
    {
        private readonly ProgramRepository _programRepository;

        public DeleteModel(ProgramRepository programRepository)
        {
            _programRepository = programRepository;
        }

        [BindProperty]
        public AcademicProgram Program { get; set; } = new AcademicProgram();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var programs = await _programRepository.GetAllAsync();

            Program = programs.FirstOrDefault(
                p => p.ProgramId == id);

            if (Program == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _programRepository.DeleteAsync(
                Program.ProgramId);

            if (result)
            {
                return RedirectToPage("/Programs/Index");
            }

            TempData["DeleteProgramMessage"] =
                "This program cannot be deleted because it has batches linked to it, or it no longer exists.";

            return RedirectToPage("/Programs/Index");
        }
    }
}

