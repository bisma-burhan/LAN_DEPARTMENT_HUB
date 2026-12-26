
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.DSA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student,Teacher")]
    public class CourseBFSModel : PageModel
    {
        private readonly BatchCourseRepository _batchCourseRepository;
        private readonly StudentRepository _studentRepository;
        private readonly TeacherCourseRepository _teacherCourseRepository;
        private readonly CourseConnectionRepository _courseConnectionRepository;

        public CourseBFSModel(
            BatchCourseRepository batchCourseRepository,
            StudentRepository studentRepository,
            TeacherCourseRepository teacherCourseRepository,
            CourseConnectionRepository courseConnectionRepository)
        {
            _batchCourseRepository = batchCourseRepository;
            _studentRepository = studentRepository;
            _teacherCourseRepository = teacherCourseRepository;
            _courseConnectionRepository = courseConnectionRepository;
        }

        public List<BatchCourse> Courses { get; set; } = new();

        public List<int> TraversalResult { get; set; } = new();

        public List<List<int>> BFSLevels { get; set; } = new();

        public List<int> DFSTraversalResult { get; set; } = new();

        public string SelectedAlgorithm { get; set; } = "BFS";

        public int? SelectedCourseId { get; set; }

        public string? SelectedCourseName { get; set; }

        public async Task<IActionResult> OnGetAsync(
            int? startCourseId,
            string? algorithm)
        {
            await LoadCoursesAsync();

            SelectedAlgorithm = algorithm?.ToUpper() == "DFS"
                ? "DFS"
                : "BFS";

            if (startCourseId.HasValue)
            {
                SelectedCourseId = startCourseId.Value;

                // Find selected course
                var selectedCourse = Courses.FirstOrDefault(
                    c => c.BatchCourseId == startCourseId.Value);

                if (selectedCourse == null)
                {
                    return Forbid();
                }

                SelectedCourseName = selectedCourse.CourseName;

                // Get courses from same batch and semester
                var graphCourses = Courses
                    .Where(c =>
                        c.BatchId == selectedCourse.BatchId &&
                        c.SemesterNumber == selectedCourse.SemesterNumber)
                    .OrderBy(c => c.CourseName)
                    .ToList();

                // Build adjacency list
                Dictionary<int, List<int>> graph = new();

                foreach (var course in graphCourses)
                {
                    graph[course.BatchCourseId] = new List<int>();
                }

                // Load actual course connections
                var connections =
                    await _courseConnectionRepository.GetAllAsync();

                // Add connections in both directions
                foreach (var connection in connections)
                {
                    if (graph.ContainsKey(connection.FromCourseId) &&
                        graph.ContainsKey(connection.ToCourseId))
                    {
                        graph[connection.FromCourseId]
                            .Add(connection.ToCourseId);

                        graph[connection.ToCourseId]
                            .Add(connection.FromCourseId);
                    }
                }

                // Execute selected algorithm
                if (SelectedAlgorithm == "BFS")
                {
                    BFSLevels = BFS.TraverseByLevels(
                        graph,
                        selectedCourse.BatchCourseId);

                    TraversalResult = BFSLevels
                        .SelectMany(level => level)
                        .ToList();
                }
                else
                {
                    DFSTraversalResult = DFS.Traverse(
                        graph,
                        selectedCourse.BatchCourseId);
                }
            }

            return Page();
        }

        private async Task LoadCoursesAsync()
        {
            var allCourses =
                await _batchCourseRepository.GetAllAsync();

            if (User.IsInRole("Student"))
            {
                string? id = User.FindFirst("StudentId")?.Value;

                if (!int.TryParse(id, out int studentId))
                {
                    Courses = new List<BatchCourse>();
                    return;
                }

                Student? student =
                    await _studentRepository.GetByIdAsync(studentId);

                if (student == null || !student.IsActive)
                {
                    Courses = new List<BatchCourse>();
                    return;
                }

                Courses = allCourses
                    .Where(c =>
                        c.BatchId == student.BatchId &&
                        c.SemesterNumber == student.CurrentSemester)
                    .ToList();
            }
            else if (User.IsInRole("Teacher"))
            {
                string? id = User.FindFirst("TeacherId")?.Value;

                if (!int.TryParse(id, out int teacherId))
                {
                    Courses = new List<BatchCourse>();
                    return;
                }

                var assignments =
                    await _teacherCourseRepository.GetByTeacherIdAsync(
                        teacherId);

                var assignedBatchCourseIds = assignments
                    .Select(tc => tc.BatchCourseId)
                    .ToHashSet();

                Courses = allCourses
                    .Where(c =>
                        assignedBatchCourseIds.Contains(c.BatchCourseId))
                    .ToList();
            }
        }
    }
}
