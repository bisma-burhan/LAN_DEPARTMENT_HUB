
namespace LAN_Department_Hub.MODELS
{
    public class Grade
    {
        public int GradeId { get; set; }
        public int SubmissionId { get; set; }
        public decimal MarksObtained { get; set; }
        public string? GradeLetter { get; set; }
        public string? Feedback { get; set; }
        public DateTime GradedAt { get; set; }
    }
}
