
namespace LAN_Department_Hub.MODELS
{
    public class TeacherQuestionBank
    {
        public int QuestionBankId { get; set; }

        public int TeacherCourseId { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public string? Topic { get; set; }

        public string? DifficultyLevel { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        // Display information
        public string CourseName { get; set; } = string.Empty;
    }
}
