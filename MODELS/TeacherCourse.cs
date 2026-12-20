
namespace LAN_Department_Hub.MODELS
{
    public class TeacherCourse
    {
        public int TeacherCourseId { get; set; }

        public int TeacherId { get; set; }

        public int BatchCourseId { get; set; }

        // Display information
        public string TeacherName { get; set; } = string.Empty;

        public string EmployeeNumber { get; set; } = string.Empty;

        public string BatchName { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public string CourseCode { get; set; } = string.Empty;

        public int SemesterNumber { get; set; }
    }
}
