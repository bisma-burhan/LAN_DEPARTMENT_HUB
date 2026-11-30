


namespace LAN_Department_Hub.MODELS
{
    public class Section
    {
        public int SectionId { get; set; }

        public int BatchId { get; set; }

        public string BatchName { get; set; } = "";

        public string ProgramName { get; set; } = "";

        public string SectionName { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}

