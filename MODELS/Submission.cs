
namespace LAN_Department_Hub.MODELS
{
    public class Submission
    {
        public int SubmissionId { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string RollNumber { get; set; } = string.Empty;

        public string TaskTitle { get; set; } = string.Empty;

        public string TaskType { get; set; } = string.Empty;


        public int? AssignmentId { get; set; }

        public int? LabTaskId { get; set; }

        public string? SubmissionText { get; set; }

        public decimal TotalMarks { get; set; }

        public decimal? MarksObtained { get; set; }


        public string? FilePath { get; set; }

        public DateTime SubmittedAt { get; set; }

        public string Status { get; set; } = "Submitted";

        public bool WasLate { get; set; }
    }
}
