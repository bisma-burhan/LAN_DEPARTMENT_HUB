using System.ComponentModel.DataAnnotations;

namespace LAN_Department_Hub.MODELS
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; } = "";

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
