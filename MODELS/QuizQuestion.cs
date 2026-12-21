namespace LAN_Department_Hub.MODELS
{
    public class QuizQuestion
    {
        public int QuestionId { get; set; }

        public int QuizId { get; set; }

        public string QuestionText { get; set; } = "";

        public int Marks { get; set; }
    }
}