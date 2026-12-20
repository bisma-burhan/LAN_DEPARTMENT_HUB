
namespace LAN_Department_Hub.MODELS
{
    public class Student
    {
        public int StudentId { get; set; }

        public string RollNumber { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public int CurrentSemester { get; set; } = 1;

        public int BatchId { get; set; }

        public int SectionId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
