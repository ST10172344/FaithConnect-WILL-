using FaithConnect.Web.Models;

namespace FaithConnect.Web.Services
{
    public interface IEventService
    {
        Task<List<Event>> GetAllEventsAsync();
        Task<List<Event>> GetUpcomingEventsAsync(int count = 3);
        Task<Event?> GetEventAsync(string eventId);
        Task<bool> RSVPToEventAsync(string eventId, string userId);
    }

    public class EventService : IEventService
    {
        private readonly IFirebaseService _firebaseService;

        public EventService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            var events = await _firebaseService.GetListAsync<Event>("events");

            if (!events.Any())
            {
                events = CreateDemoEvents();
            }

            return events.OrderBy(e => e.Date).ToList();
        }

        public async Task<List<Event>> GetUpcomingEventsAsync(int count = 3)
        {
            var events = await GetAllEventsAsync();
            return events.Where(e => e.IsUpcoming).Take(count).ToList();
        }

        public async Task<Event?> GetEventAsync(string eventId)
        {
            return await _firebaseService.GetAsync<Event>($"events/{eventId}");
        }

        public async Task<bool> RSVPToEventAsync(string eventId, string userId)
        {
            try
            {
                var eventItem = await GetEventAsync(eventId);
                if (eventItem != null && eventItem.IsUpcoming)
                {
                    // Add user to attendees
                    eventItem.Attendees[userId] = true;
                    await _firebaseService.UpdateAsync($"events/{eventId}", eventItem);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private List<Event> CreateDemoEvents()
        {
            var now = DateTimeOffset.UtcNow;

            return new List<Event>
            {
                new Event
                {
                    Id = "1",
                    Title = "Sunday Worship Service",
                    Description = "Join us for our weekly worship service with communion. All are welcome!",
                    Date = now.AddDays(2).AddHours(10).ToUnixTimeMilliseconds(), // Next Sunday 10 AM
                    Location = "Main Sanctuary",
                    MaxAttendees = 200,
                    Category = "service"
                },
                new Event
                {
                    Id = "2",
                    Title = "Youth Group Meeting",
                    Description = "Weekly youth group for ages 13-18. Games, worship, and Bible study.",
                    Date = now.AddDays(4).AddHours(18).ToUnixTimeMilliseconds(), // Wednesday 6 PM
                    Location = "Youth Center",
                    MaxAttendees = 50,
                    Category = "youth"
                },
                new Event
                {
                    Id = "3",
                    Title = "Men's Breakfast",
                    Description = "Monthly men's breakfast and fellowship. Great food and conversation.",
                    Date = now.AddDays(7).AddHours(8).ToUnixTimeMilliseconds(), // Saturday 8 AM
                    Location = "Fellowship Hall",
                    MaxAttendees = 40,
                    Category = "fellowship"
                },
                new Event
                {
                    Id = "4",
                    Title = "Women's Bible Study",
                    Description = "Weekly women's Bible study on the book of Ruth.",
                    Date = now.AddDays(1).AddHours(19).ToUnixTimeMilliseconds(), // Tuesday 7 PM
                    Location = "Room 201",
                    MaxAttendees = 25,
                    Category = "study"
                }
            };
        }
    }
}