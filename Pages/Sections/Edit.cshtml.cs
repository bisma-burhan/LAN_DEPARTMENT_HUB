
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Sections
{
    [Authorize(Roles = "Admin")]

    public class EditModel : PageModel
    {
        private readonly SectionRepository _sectionRepository;
        private readonly BatchRepository _batchRepository;

        public EditModel(
            SectionRepository sectionRepository,
            BatchRepository batchRepository)
        {
            _sectionRepository = sectionRepository;
            _batchRepository = batchRepository;
        }

        [BindProperty]
        public Section Section { get; set; } = new Section();

        public List<SelectListItem> BatchList { get; set; } = new List<SelectListItem>();

        private async Task LoadBatchesAsync()
        {
            var batches = await _batchRepository.GetAllAsync();

            BatchList = batches.Select(b => new SelectListItem
            {
                Value = b.BatchId.ToString(),
                Text = b.BatchName
            }).ToList();
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var sections = await _sectionRepository.GetAllAsync();

            Section = sections.FirstOrDefault(s => s.SectionId == id);

            if (Section == null)
            {
                return NotFound();
            }

            await LoadBatchesAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadBatchesAsync();
                return Page();
            }

            bool result = await _sectionRepository.UpdateAsync(Section);

            if (result)
            {
                return RedirectToPage("/Sections/Index");
            }

            await LoadBatchesAsync();

            ModelState.AddModelError(
                string.Empty,
                "Unable to update section.");

            return Page();
        }
    }
}

