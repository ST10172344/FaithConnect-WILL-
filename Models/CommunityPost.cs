namespace FaithConnect.Web.Models
{
    public class CommunityPost : BaseModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserImage { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string ImageUrl { get; set; } = string.Empty;
        public int Likes { get; set; }
        public List<string> Comments { get; set; } = new List<string>();
        public string Type { get; set; } = "testimony"; // testimony, prayer, announcement, question
    }
}