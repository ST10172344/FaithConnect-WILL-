namespace FaithConnect.Web.Models.ViewModels
{
    public class PrayerViewModel
    {
        public List<Prayer> CommunityPrayers { get; set; } = new List<Prayer>();
        public List<Prayer> MyPrayers { get; set; } = new List<Prayer>();
        public int SelectedTab { get; set; }
        public PrayerSubmissionModel NewPrayer { get; set; } = new PrayerSubmissionModel();
    }

    public class PrayerSubmissionModel
    {
        public string Content { get; set; } = string.Empty;
        public bool IsAnonymous { get; set; }
    }
}