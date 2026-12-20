namespace LAN_Department_Hub.MODELS
{
    public class BatchCourse
    {
        public int BatchCourseId { get; set; }

        public int BatchId { get; set; }

        public int CourseId { get; set; }

        public int SemesterNumber { get; set; }

        // Display information
        public string BatchName { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public string CourseCode { get; set; } = string.Empty;
    }
}