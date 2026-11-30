
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Batches
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly BatchRepository _batchRepository;
        private readonly ProgramRepository _programRepository;

        public IndexModel(
            BatchRepository batchRepository,
            ProgramRepository programRepository)
        {
            _batchRepository = batchRepository;
            _programRepository = programRepository;
        }

        public List<Batch> Batches { get; set; }
            = new List<Batch>();

        public List<SelectListItem> ProgramList { get; set; }
            = new List<SelectListItem>();

        [BindProperty]
        public Batch NewBatch { get; set; } = new Batch();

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

            bool result = await _batchRepository.AddAsync(NewBatch);

            if (result)
            {
                return RedirectToPage("/Batches/Index");
            }

            ModelState.AddModelError(
                string.Empty, "Unable to save the batch.");

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            var programs = await _programRepository.GetAllAsync();

            ProgramList = programs
                .Where(p => p.IsActive)
                .Select(p => new SelectListItem
                {
                    Value = p.ProgramId.ToString(),
                    Text = p.ProgramName
                }).ToList();

            Batches = await _batchRepository.GetAllAsync();
        }
    }
}
