
namespace LAN_Department_Hub.MODELS
{
    public class StudentQuizResult
    {
        public int AttemptId { get; set; }
        public int QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;

        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;

        public int Score { get; set; }
        public int TotalMarks { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }

        public decimal Percentage { get; set; }
        public int TotalQuestions { get; set; }
    }
}
