
namespace LAN_Department_Hub.MODELS
{
    public class StudentGrade
    {
        public int GradeId { get; set; }
        public int SubmissionId { get; set; }

        public string TaskTitle { get; set; } = string.Empty;

        public string TaskType { get; set; } = string.Empty;

        public decimal TotalMarks { get; set; }

        public decimal MarksObtained { get; set; }

        public string? GradeLetter { get; set; }

        public string? Feedback { get; set; }

        public DateTime GradedAt { get; set; }
    }
}
