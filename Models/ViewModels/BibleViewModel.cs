namespace FaithConnect.Web.Models.ViewModels
{
    public class BibleViewModel
    {
        public BibleVerse? DailyVerse { get; set; }
        public List<ReadingPlan> ReadingPlans { get; set; } = new List<ReadingPlan>();
        public List<BibleVerse> Bookmarks { get; set; } = new List<BibleVerse>();
    }
}