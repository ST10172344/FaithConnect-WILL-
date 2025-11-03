namespace FaithConnect.Web.Models.ViewModels
{
    public class SermonsViewModel
    {
        public List<Sermon> Sermons { get; set; } = new List<Sermon>();
        public Sermon? FeaturedSermon { get; set; }
        public string SelectedFilter { get; set; } = "All";
    }
}