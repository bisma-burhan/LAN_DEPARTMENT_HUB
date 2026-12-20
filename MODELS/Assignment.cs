
namespace LAN_Department_Hub.MODELS
{
    public class Assignment
    {
        public int AssignmentId { get; set; }

        public int TeacherCourseId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime AssignedDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal TotalMarks { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
