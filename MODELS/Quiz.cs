
namespace LAN_Department_Hub.MODELS
{
    public class Quiz
    {
        public int QuizId { get; set; }

        public int TeacherCourseId { get; set; }

        public string QuizTitle { get; set; } = "";

        public string? Description { get; set; }

        public int TotalMarks { get; set; }

        public int DurationMinutes { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
