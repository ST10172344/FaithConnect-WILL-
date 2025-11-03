namespace FaithConnect.Web.Models.ViewModels
{
    public class EventsViewModel
    {
        public List<Event> Events { get; set; } = new List<Event>();
        public string SearchQuery { get; set; } = string.Empty;
    }
}