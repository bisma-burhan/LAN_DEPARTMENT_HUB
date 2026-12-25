
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherResourcesModel : PageModel
    {
        private readonly TeacherCourseRepository _teacherCourseRepository;
        private readonly ResourceRepository _resourceRepository;
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 10 * 1024 * 1024;

        public TeacherResourcesModel(
            TeacherCourseRepository teacherCourseRepository,
            ResourceRepository resourceRepository,
            IWebHostEnvironment environment)
        {
            _teacherCourseRepository = teacherCourseRepository;
            _resourceRepository = resourceRepository;
            _environment = environment;
        }

        public List<TeacherCourse> AssignedCourses { get; set; } = new();

        public List<Resource> Resources { get; set; } = new();

        [BindProperty]
        public Resource NewResource { get; set; } = new();

        [BindProperty]
        public IFormFile? UploadedFile { get; set; }

        private int GetTeacherId()
        {
            string? id = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(id, out int teacherId)
                ? teacherId
                : 0;
        }

        private async Task LoadAssignedCoursesAsync(int teacherId)
        {
            AssignedCourses =
                await _teacherCourseRepository.GetByTeacherIdAsync(teacherId);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            await LoadAssignedCoursesAsync(teacherId);
            Resources = await _resourceRepository.GetResourcesByTeacherAsync(teacherId);

            return Page();
        }

        // UPLOAD RESOURCE
        public async Task<IActionResult> OnPostUploadAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            await LoadAssignedCoursesAsync(teacherId);

            if (!ModelState.IsValid)
                return Page();

            // Verify that the selected course belongs to this teacher
            bool ownsCourse = AssignedCourses.Any(
                c => c.TeacherCourseId == NewResource.TeacherCourseId);

            if (!ownsCourse)
            {
                ModelState.AddModelError(
                    "NewResource.TeacherCourseId",
                    "You cannot upload resources for an unassigned course.");

                return Page();
            }

            if (UploadedFile == null || UploadedFile.Length == 0)
            {
                ModelState.AddModelError(
                    "UploadedFile", "Please select a file.");

                return Page();
            }

            if (UploadedFile.Length > MaxFileSize)
            {
                ModelState.AddModelError(
                    "UploadedFile", "Maximum file size is 10 MB.");

                return Page();
            }

            string extension =
                Path.GetExtension(UploadedFile.FileName).ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".pdf", ".doc", ".docx", ".ppt", ".pptx"
            };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "UploadedFile", "This file format is not allowed.");

                return Page();
            }

            if (!await IsValidFileSignatureAsync(UploadedFile, extension))
            {
                ModelState.AddModelError(
                    "UploadedFile", "The file content does not match its extension.");

                return Page();
            }

            string contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                _ => "application/octet-stream"
            };

            // Store files outside wwwroot
            string folderPath = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Resources");

            Directory.CreateDirectory(folderPath);

            string storedFileName =
                Guid.NewGuid().ToString("N") + extension;

            string fullPath = Path.Combine(folderPath, storedFileName);

            try
            {
                using (FileStream stream = new FileStream(
                    fullPath, FileMode.CreateNew, FileAccess.Write))
                {
                    await UploadedFile.CopyToAsync(stream);
                }

                NewResource.OriginalFileName =
                    Path.GetFileName(UploadedFile.FileName);

                NewResource.StoredFileName = storedFileName;
                NewResource.ContentType = contentType;
                NewResource.FileSize = UploadedFile.Length;

                bool saved =
                    await _resourceRepository.AddResourceAsync(NewResource);

                if (!saved)
                {
                    System.IO.File.Delete(fullPath);

                    ModelState.AddModelError(
                        string.Empty, "Resource could not be saved.");

                    return Page();
                }

                TempData["SuccessMessage"] =
                    "Resource uploaded successfully!";

                return RedirectToPage();
            }
            catch
            {
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);

                throw;
            }
        }


        public async Task<IActionResult> OnGetDownloadAsync(int id)
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            Resource? resource =
                await _resourceRepository.GetResourceForTeacherAsync(id, teacherId);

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

        // BASIC FILE SIGNATURE VALIDATION
        private async Task<bool> IsValidFileSignatureAsync(
            IFormFile file, string extension)
        {
            byte[] header = new byte[8];

            using Stream stream = file.OpenReadStream();

            int bytesRead = await stream.ReadAsync(
                header, 0, header.Length);

            if (bytesRead < 2)
                return false;

            // PDF signature
            if (extension == ".pdf")
            {
                return bytesRead >= 5 &&
                    header[0] == 0x25 &&
                    header[1] == 0x50 &&
                    header[2] == 0x44 &&
                    header[3] == 0x46 &&
                    header[4] == 0x2D;
            }

            // DOCX and PPTX are ZIP-based formats
            if (extension == ".docx" || extension == ".pptx")
            {
                return header[0] == 0x50 && header[1] == 0x4B;
            }

            // Older DOC and PPT files use OLE signature
            if (extension == ".doc" || extension == ".ppt")
            {
                return bytesRead >= 8 &&
                    header[0] == 0xD0 &&
                    header[1] == 0xCF &&
                    header[2] == 0x11 &&
                    header[3] == 0xE0 &&
                    header[4] == 0xA1 &&
                    header[5] == 0xB1 &&
                    header[6] == 0x1A &&
                    header[7] == 0xE1;
            }

            return false;
        }
    }
}
