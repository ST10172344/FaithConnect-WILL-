namespace FaithConnect.Web.Models
{
    public class ReadingPlan : BaseModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int Progress { get; set; }
        public List<string> Verses { get; set; } = new List<string>();
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public string Category { get; set; } = string.Empty;
    }
}