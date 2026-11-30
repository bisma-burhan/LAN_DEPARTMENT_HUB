
namespace LAN_Department_Hub.MODELS
{
    public class Batch
    {
        public int BatchId { get; set; }

        public int ProgramId { get; set; }

        public string ProgramName { get; set; } = "";

        public string BatchName { get; set; } = "";

        public int? StartYear { get; set; }

        public int? EndYear { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
