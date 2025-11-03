using FaithConnect.Web.Models;
using FaithConnect.Web.Models.ViewModels;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        public async Task<IActionResult> Index(string searchQuery = "")
        {
            try
            {
                var events = await _eventService.GetAllEventsAsync() ?? new List<Event>();

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    events = events.Where(e =>
                        e.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                        e.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                        e.Location.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                var viewModel = new EventsViewModel
                {
                    Events = events,
                    SearchQuery = searchQuery
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                var errorViewModel = new EventsViewModel
                {
                    Events = new List<Event>(),
                    SearchQuery = searchQuery
                };
                return View(errorViewModel);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RSVP(string eventId)
        {
            var userId = GetCurrentUserId();
            var success = await _eventService.RSVPToEventAsync(eventId, userId);

            if (success)
            {
                TempData["SuccessMessage"] = "RSVP successful! We look forward to seeing you.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to RSVP. Please try again.";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(string id)
        {
            var eventItem = await _eventService.GetEventAsync(id);

            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }
}