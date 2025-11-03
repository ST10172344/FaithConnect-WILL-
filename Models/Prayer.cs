namespace FaithConnect.Web.Models
{
    public class Prayer : BaseModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsAnonymous { get; set; }
        public string Status { get; set; } = "pending"; // pending, approved
        public int PrayerCount { get; set; }
    }
}