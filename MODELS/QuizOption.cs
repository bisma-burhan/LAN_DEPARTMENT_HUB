namespace LAN_Department_Hub.MODELS
{
    public class QuizOption
    {
        public int OptionId { get; set; }

        public int QuestionId { get; set; }

        public string OptionText { get; set; } = "";

        public bool IsCorrect { get; set; }
    }
}