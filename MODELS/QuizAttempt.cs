namespace LAN_Department_Hub.MODELS
{
    public class QuizAttempt
    {
        public int AttemptId { get; set; }

        public int QuizId { get; set; }

        public int StudentId { get; set; }

        public int Score { get; set; }

        public int TotalMarks { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public bool IsSubmitted { get; set; }
    }
}