namespace FaithConnect.Web.Models
{
    public class User : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public string MembershipStatus { get; set; } = "member";
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // NEW: Added role field
    }
}