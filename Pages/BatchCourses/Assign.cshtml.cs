
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.Pages.BatchCourses
{
    [Authorize(Roles = "Admin")]
    public class AssignModel : PageModel
    {
        private readonly BatchCourseService _batchCourseService;
        private readonly DatabaseConnection _database;

        public AssignModel(
            BatchCourseService batchCourseService,
            DatabaseConnection database)
        {
            _batchCourseService = batchCourseService;
            _database = database;
        }

        public List<BatchCourse> Assignments { get; set; } = new();
        public List<Batch> Batches { get; set; } = new();
        public List<Course> Courses { get; set; } = new();

        [BindProperty]
        public int BatchId { get; set; }

        [BindProperty]
        public int CourseId { get; set; }
        [BindProperty]
        public int SemesterNumber { get; set; }
        public string Message { get; set; } = "";

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            BatchCourse assignment = new BatchCourse
            {
                BatchId = BatchId,
                CourseId = CourseId,
                SemesterNumber = SemesterNumber
            };

            try
            {
                bool result = await _batchCourseService.AddAsync(assignment);

                Message = result
                    ? "Course successfully assigned to batch and semester."
                    : "Invalid batch, course, or semester. Please check your selection.";
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                Message = "This course is already assigned to this batch.";
            }

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            Assignments = await _batchCourseService.GetAllAsync();

            Batches.Clear();
            Courses.Clear();

            using (var connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string batchQuery = @"
                    SELECT BatchId, BatchName
                    FROM Batches
                    WHERE IsActive = 1
                    ORDER BY BatchName";

                using (var command = new SqlCommand(batchQuery, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Batches.Add(new Batch
                        {
                            BatchId = reader.GetInt32(0),
                            BatchName = reader.GetString(1)
                        });
                    }
                }

                string courseQuery = @"
                    SELECT CourseId, CourseName, CourseCode
                    FROM Courses
                    WHERE IsActive = 1
                    ORDER BY CourseName";

                using (var command = new SqlCommand(courseQuery, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            CourseCode = reader.GetString(2)
                        });
                    }
                }
            }
        }
    }
}
