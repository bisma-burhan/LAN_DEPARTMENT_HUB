
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Sections
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly SectionRepository _sectionRepository;

        public DeleteModel(SectionRepository sectionRepository)
        {
            _sectionRepository = sectionRepository;
        }

        [BindProperty]
        public Section Section { get; set; } = new Section();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var sections = await _sectionRepository.GetAllAsync();

            Section = sections.FirstOrDefault(s => s.SectionId == id);

            if (Section == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool result = await _sectionRepository.DeleteAsync(
                Section.SectionId);

            if (result)
            {
                return RedirectToPage("/Sections/Index");
            }

            TempData["DeleteSectionMessage"] =
                "Unable to delete this section.";

            return RedirectToPage("/Sections/Index");
        }
    }
}
