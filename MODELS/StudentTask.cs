namespace LAN_Department_Hub.MODELS
{
    public class StudentTask
    {
        public int? AssignmentId { get; set; }
        public int? LabTaskId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public DateTime AssignedDate { get; set; }
        public DateTime DueDate { get; set; }

        public decimal TotalMarks { get; set; }

        public string TaskType { get; set; } = string.Empty;

        public string SubmissionStatus { get; set; } = "Not Submitted";

        public DateTime? SubmittedAt { get; set; }

        public bool WasLate { get; set; }
    }
}