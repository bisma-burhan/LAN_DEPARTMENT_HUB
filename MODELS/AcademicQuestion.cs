
namespace LAN_Department_Hub.MODELS
{
    public class AcademicQuestion
    {
        public int AcademicQuestionId { get; set; }

        public int StudentId { get; set; }

        public int TeacherCourseId { get; set; }

        public string QuestionTitle { get; set; } = string.Empty;

        public string QuestionText { get; set; } = string.Empty;

        public DateTime PostedAt { get; set; }

        public bool IsActive { get; set; }

        // Display information
        public string StudentName { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;
    }
}
