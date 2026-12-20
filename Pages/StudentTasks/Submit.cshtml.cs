
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages.StudentTasks
{
    [Authorize(Roles = "Student")]
    public class SubmitModel : PageModel
    {
        private readonly StudentRepository _studentRepository;
        private readonly SubmissionRepository _submissionRepository;
        private readonly IWebHostEnvironment _environment;

        public SubmitModel(
            StudentRepository studentRepository,
            SubmissionRepository submissionRepository,
            IWebHostEnvironment environment)
        {
            _studentRepository = studentRepository;
            _submissionRepository = submissionRepository;
            _environment = environment;
        }

        public StudentTask? SelectedTask { get; set; }

        [BindProperty]
        public int? AssignmentId { get; set; }

        [BindProperty]
        public int? LabTaskId { get; set; }

        [BindProperty]
        public string? SubmissionText { get; set; }

        [BindProperty]
        public IFormFile? UploadedFile { get; set; }

        public string? ErrorMessage { get; set; }

        private bool TryGetStudentId(out int studentId)
        {
            return int.TryParse(
                User.FindFirst("StudentId")?.Value,
                out studentId);
        }



        private async Task LoadSelectedTaskAsync(int studentId)
        {
            var tasks = await _studentRepository
                .GetAvailableTasksAsync(studentId);

            if (AssignmentId.HasValue)
            {
                SelectedTask = tasks.FirstOrDefault(t =>
                    t.AssignmentId == AssignmentId.Value);
            }
            else if (LabTaskId.HasValue)
            {
                SelectedTask = tasks.FirstOrDefault(t =>
                    t.LabTaskId == LabTaskId.Value);
            }
            else
            {
                SelectedTask = null;
            }
        }


        public async Task<IActionResult> OnGetAsync(
            int? assignmentId,
            int? labTaskId)
        {
            if (!TryGetStudentId(out int studentId))
                return Forbid();

            AssignmentId = assignmentId;
            LabTaskId = labTaskId;

            if (AssignmentId.HasValue == LabTaskId.HasValue)
                return BadRequest();

            await LoadSelectedTaskAsync(studentId);

            if (SelectedTask == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!TryGetStudentId(out int studentId))
                return Forbid();

            if (AssignmentId.HasValue == LabTaskId.HasValue)
                return BadRequest();

            await LoadSelectedTaskAsync(studentId);

            if (SelectedTask == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(SubmissionText)
                && UploadedFile == null)
            {
                ErrorMessage =
                    "Please write an answer or upload a file.";

                return Page();
            }

            // Validate uploaded file
            if (UploadedFile != null)
            {
                if (UploadedFile.Length == 0)
                {
                    ErrorMessage = "The uploaded file is empty.";
                    return Page();
                }

                if (UploadedFile.Length > 10 * 1024 * 1024)
                {
                    ErrorMessage =
                        "File size must not exceed 10 MB.";

                    return Page();
                }

                string extension =
                    Path.GetExtension(UploadedFile.FileName)
                        .ToLowerInvariant();

                string[] allowedExtensions =
                {
                    ".pdf", ".doc", ".docx", ".txt", ".zip"
                };

                if (!allowedExtensions.Contains(extension))
                {
                    ErrorMessage =
                        "Only PDF, DOC, DOCX, TXT and ZIP files are allowed.";

                    return Page();
                }
            }

            string? savedFilePath = null;

            try
            {
                // Save uploaded file
                if (UploadedFile != null)
                {
                    string uploadFolder = Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "submissions");

                    Directory.CreateDirectory(uploadFolder);

                    string fileName =
                        Guid.NewGuid().ToString("N") +
                        Path.GetExtension(UploadedFile.FileName)
                            .ToLowerInvariant();

                    string fullPath =
                        Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(
                        fullPath, FileMode.Create))
                    {
                        await UploadedFile.CopyToAsync(stream);
                    }

                    savedFilePath =
                        "/uploads/submissions/" + fileName;
                }

                var submission = new Submission
                {
                    StudentId = studentId,
                    AssignmentId = AssignmentId,
                    LabTaskId = LabTaskId,
                    SubmissionText = string.IsNullOrWhiteSpace(
                        SubmissionText) ? null : SubmissionText,
                    FilePath = savedFilePath,
                    Status = "Submitted"
                };

                bool saved = await _submissionRepository
                    .AddAsync(submission);

                // Handle duplicate or failed submission
                if (!saved)
                {
                    if (savedFilePath != null)
                    {
                        string fullPath = Path.Combine(
                            _environment.WebRootPath,
                            savedFilePath.TrimStart('/')
                                .Replace(
                                    '/',
                                    Path.DirectorySeparatorChar));

                        if (System.IO.File.Exists(fullPath))
                            System.IO.File.Delete(fullPath);
                    }

                    ErrorMessage =
                        "You have already submitted this task or the task could not be found.";

                    return Page();
                }

                TempData["SuccessMessage"] =
                    "Your work has been submitted successfully!";

                return RedirectToPage("/StudentTasks/Index");
            }
            catch
            {
                // Clean up uploaded file if an error occurs
                if (savedFilePath != null)
                {
                    string fullPath = Path.Combine(
                        _environment.WebRootPath,
                        savedFilePath.TrimStart('/')
                            .Replace(
                                '/',
                                Path.DirectorySeparatorChar));

                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }

                ErrorMessage =
                    "An error occurred while submitting your work. Please try again.";

                return Page();
            }
        }
    }
}
