namespace FaithConnect.Web.Models
{
    public class Sermon : BaseModel
    {
        public string Title { get; set; } = string.Empty;
        public string Preacher { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string AudioUrl { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public string YouTubeVideoId { get; set; } = string.Empty; // NEW: For YouTube integration
        public string Description { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Series { get; set; } = string.Empty;
        public int ViewCount { get; set; } // NEW: Track views
        public string ThumbnailUrl { get; set; } = string.Empty; // NEW: YouTube thumbnail
    }
}