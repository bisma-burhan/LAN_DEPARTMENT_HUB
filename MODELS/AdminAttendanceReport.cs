namespace LAN_Department_Hub.MODELS
{
    public class AdminAttendanceReport
    {
        public int AttendanceSessionId { get; set; }

        public DateTime SessionDate { get; set; }

        public string CourseName { get; set; } = "";

        public string CourseCode { get; set; } = "";

        public string BatchName { get; set; } = "";

        public int TotalStudents { get; set; }

        public int PresentCount { get; set; }

        public int AbsentCount { get; set; }

        public decimal AttendancePercentage { get; set; }
    }
}