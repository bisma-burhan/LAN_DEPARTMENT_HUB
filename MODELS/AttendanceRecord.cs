
namespace LAN_Department_Hub.MODELS
{
    public class AttendanceRecord
    {
        public int AttendanceRecordId { get; set; }

        public int AttendanceSessionId { get; set; }

        public int StudentId { get; set; }

        public string Status { get; set; } = "Absent";

        public DateTime? MarkedAt { get; set; }

        public int MarkedByTeacherId { get; set; }

        // Student information for the attendance page
        public string StudentName { get; set; } = string.Empty;

        public string RollNumber { get; set; } = string.Empty;
    }
}
