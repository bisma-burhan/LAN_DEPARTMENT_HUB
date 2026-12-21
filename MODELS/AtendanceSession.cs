
namespace LAN_Department_Hub.MODELS
{
    public class AttendanceSession
    {
        public int AttendanceSessionId { get; set; }

        public int TeacherCourseId { get; set; }

        public DateTime SessionDate { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        // Display information
        public string CourseName { get; set; } = string.Empty;

        public string CourseCode { get; set; } = string.Empty;

        public string BatchName { get; set; } = string.Empty;
    }
}
