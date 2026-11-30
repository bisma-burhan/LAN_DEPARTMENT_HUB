namespace LAN_Department_Hub.MODELS
{
    public class AcademicProgram
    {
        public int ProgramId { get; set; }

        public int DepartmentId { get; set; }

        public string ProgramName { get; set; } = "";

        public int? Duration { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
