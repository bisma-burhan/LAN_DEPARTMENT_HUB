
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Batches
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly BatchRepository _batchRepository;
        private readonly ProgramRepository _programRepository;

        public EditModel(
            BatchRepository batchRepository,
            ProgramRepository programRepository)
        {
            _batchRepository = batchRepository;
            _programRepository = programRepository;
        }

        [BindProperty]
        public Batch Batch { get; set; } = new Batch();

        public List<SelectListItem> ProgramList { get; set; }
            = new List<SelectListItem>();

        private async Task LoadProgramsAsync()
        {
            var programs = await _programRepository.GetAllAsync();

            ProgramList = programs.Select(p => new SelectListItem
            {
                Value = p.ProgramId.ToString(),
                Text = p.ProgramName
            }).ToList();
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var batches = await _batchRepository.GetAllAsync();

            Batch = batches.FirstOrDefault(
                b => b.BatchId == id);

            if (Batch == null)
            {
                return NotFound();
            }

            await LoadProgramsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadProgramsAsync();
                return Page();
            }

            bool result = await _batchRepository.UpdateAsync(Batch);

            if (result)
            {
                return RedirectToPage("/Batches/Index");
            }

            await LoadProgramsAsync();

            ModelState.AddModelError(
                string.Empty, "Unable to update batch.");

            return Page();
        }
    }
}

