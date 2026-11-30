
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Sections
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly SectionRepository _sectionRepository;
        private readonly BatchRepository _batchRepository;
        private readonly ProgramRepository _programRepository;

        public IndexModel(
            SectionRepository sectionRepository,
            BatchRepository batchRepository,
            ProgramRepository programRepository)
        {
            _sectionRepository = sectionRepository;
            _batchRepository = batchRepository;
            _programRepository = programRepository;
        }

        public List<Section> Sections { get; set; }
            = new List<Section>();

        public List<SelectListItem> ProgramList { get; set; }
            = new List<SelectListItem>();

        public List<Batch> BatchList { get; set; }
            = new List<Batch>();

        [BindProperty]
        public int SelectedProgramId { get; set; }

        [BindProperty]
        public Section NewSection { get; set; } = new Section();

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

            var batches = await _batchRepository.GetAllAsync();

            bool validBatch = batches.Any(b =>
                b.BatchId == NewSection.BatchId &&
                b.ProgramId == SelectedProgramId &&
                b.IsActive);

            if (!validBatch)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please select a valid active batch for the selected program.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            bool result = await _sectionRepository.AddAsync(NewSection);

            if (result)
            {
                return RedirectToPage("/Sections/Index");
            }

            ModelState.AddModelError(
                string.Empty, "Unable to save the section.");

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

            var batches = await _batchRepository.GetAllAsync();

            BatchList = batches
                .Where(b => b.IsActive)
                .ToList();

            Sections = await _sectionRepository.GetAllAsync();
        }
    }
}
