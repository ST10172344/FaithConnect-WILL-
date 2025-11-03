namespace FaithConnect.Web.Models
{
    public class BibleVerse : BaseModel
    {
        public string Book { get; set; } = string.Empty;
        public int Chapter { get; set; }
        public int Verse { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public List<string> Topics { get; set; } = new List<string>();
    }
}