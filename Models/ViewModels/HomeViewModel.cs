namespace FaithConnect.Web.Models.ViewModels
{
    public class HomeViewModel
    {
        public User? CurrentUser { get; set; }
        public List<Event> UpcomingEvents { get; set; } = new List<Event>();
        public List<Sermon> RecentSermons { get; set; } = new List<Sermon>();
        public BibleVerse? DailyVerse { get; set; }
    }
}