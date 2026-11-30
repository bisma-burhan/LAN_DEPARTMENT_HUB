
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Batches
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly BatchRepository _batchRepository;

        public DeleteModel(BatchRepository batchRepository)
        {
            _batchRepository = batchRepository;
        }

        [BindProperty]
        public Batch Batch { get; set; } = new Batch();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var batches = await _batchRepository.GetAllAsync();

            Batch = batches.FirstOrDefault(
                b => b.BatchId == id);

            if (Batch == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _batchRepository.DeleteAsync(
                Batch.BatchId);

            if (result)
            {
                return RedirectToPage("/Batches/Index");
            }

            TempData["DeleteBatchMessage"] =
                "This batch cannot be deleted because it has sections linked to it, or it no longer exists.";

            return RedirectToPage("/Batches/Index");
        }
    }
}

