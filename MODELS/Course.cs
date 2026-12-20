
namespace LAN_Department_Hub.MODELS
{
    public class Course
    {
        public int CourseId { get; set; }

        public int ProgramId { get; set; }

        public string CourseCode { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public int CreditHours { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
