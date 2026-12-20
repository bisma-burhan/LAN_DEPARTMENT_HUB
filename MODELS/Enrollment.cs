
namespace LAN_Department_Hub.MODELS
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public string Status { get; set; } = "Enrolled";

        // COURSE INFORMATION FOR STUDENT DISPLAY
        public string CourseName { get; set; } = string.Empty;

        public string CourseCode { get; set; } = string.Empty;

        public int CreditHours { get; set; }
    }
}
