
namespace LAN_Department_Hub.MODELS
{
    public class AcademicAnswer
    {
        public int AcademicAnswerId { get; set; }

        public int AcademicQuestionId { get; set; }

        public int UserId { get; set; }

        public string UserRole { get; set; } = string.Empty;

        public string AnswerText { get; set; } = string.Empty;

        public DateTime AnsweredAt { get; set; }

        public bool IsActive { get; set; }

        // Display information
        public string UserName { get; set; } = string.Empty;
    }
}
