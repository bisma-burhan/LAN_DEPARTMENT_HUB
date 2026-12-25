
using System;

namespace LAN_Department_Hub.MODELS
{
    public class Resource
    {
        public int ResourceId { get; set; }

        public int TeacherCourseId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; }

        public bool IsActive { get; set; }
    }
}
