namespace FaithConnect.Web.Models
{
    public class Donation : BaseModel
    {
        public string UserId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "completed";
        public string TransactionId { get; set; } = string.Empty;
    }
}