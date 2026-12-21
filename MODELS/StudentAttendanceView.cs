
namespace LAN_Department_Hub.MODELS
{
    public class StudentAttendanceView
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;

        public int TotalSessions { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }

        public decimal AttendancePercentage { get; set; }
    }

    public class StudentAttendanceRecordView
    {
        public int AttendanceSessionId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
