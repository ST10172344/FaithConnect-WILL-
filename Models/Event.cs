namespace FaithConnect.Web.Models
{
    public class Event : BaseModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public long Date { get; set; } // Stored as timestamp for Firebase compatibility
        public string Location { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int MaxAttendees { get; set; }
        public Dictionary<string, bool> Attendees { get; set; } = new Dictionary<string, bool>();
        public string Category { get; set; } = "service";

        // Helper properties (not stored in Firebase)
        public DateTime DateObject => DateTimeOffset.FromUnixTimeMilliseconds(Date).UtcDateTime;
        public bool IsUpcoming => Date > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        public string FormattedDate => DateObject.ToString("MMM dd, yyyy hh:mm tt");
    }
}