
namespace LAN_Department_Hub.MODELS
{
    public class ApplicationUser
    {
        public int UserID { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public string Role { get; set; } = "";

        public int? StudentId { get; set; }
        public int? TeacherId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
