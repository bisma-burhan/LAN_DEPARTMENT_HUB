
namespace LAN_Department_Hub.MODELS
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        public string EmployeeNumber { get; set; } = string.Empty;

        public string TeacherName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Designation { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
    }
}
