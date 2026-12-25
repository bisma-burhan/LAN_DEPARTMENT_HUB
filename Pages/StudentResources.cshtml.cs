
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentResourcesModel : PageModel
    {
        private readonly ResourceRepository _resourceRepository;
        private readonly IWebHostEnvironment _environment;

        public StudentResourcesModel(
            ResourceRepository resourceRepository,
            IWebHostEnvironment environment)
        {
            _resourceRepository = resourceRepository;
            _environment = environment;
        }

        public List<Resource> Resources { get; set; } = new();

        private int GetStudentId()
        {
            string? id = User.FindFirst("StudentId")?.Value;

            return int.TryParse(id, out int studentId)
                ? studentId
                : 0;
        }

        // LOAD STUDENT RESOURCES
        public async Task<IActionResult> OnGetAsync()
        {
            int studentId = GetStudentId();

            if (studentId <= 0)
                return Forbid();

            Resources =
                await _resourceRepository.GetResourcesForStudentAsync(studentId);

            return Page();
        }

        // DOWNLOAD STUDENT RESOURCE
        public async Task<IActionResult> OnGetDownloadAsync(int id)
        {
            int studentId = GetStudentId();

            if (studentId <= 0)
                return Forbid();

            Resource? resource =
                await _resourceRepository.GetResourceForStudentAsync(
                    id, studentId);

            if (resource == null)
                return NotFound();

            string folderPath = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Resources");

            string filePath = Path.Combine(
                folderPath,
                resource.StoredFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            return PhysicalFile(
                filePath,
                resource.ContentType,
                Path.GetFileName(resource.OriginalFileName));
        }
    }
}