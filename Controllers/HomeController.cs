using FaithConnect.Web.Models;
using FaithConnect.Web.Models.ViewModels;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaithConnect.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEventService _eventService;
        private readonly ISermonService _sermonService;
        private readonly IBibleService _bibleService;
        private readonly IAuthService _authService;

        public HomeController(IEventService eventService, ISermonService sermonService,
                            IBibleService bibleService, IAuthService authService)
        {
            _eventService = eventService;
            _sermonService = sermonService;
            _bibleService = bibleService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var viewModel = new HomeViewModel
                {
                    CurrentUser = await _authService.GetCurrentUserAsync(User),
                    UpcomingEvents = await _eventService.GetUpcomingEventsAsync(3) ?? new List<Event>(),
                    RecentSermons = await _sermonService.GetRecentSermonsAsync(2) ?? new List<Sermon>(),
                    DailyVerse = await _bibleService.GetDailyVerseAsync()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Return a default view model if there's an error
                var errorViewModel = new HomeViewModel
                {
                    CurrentUser = null,
                    UpcomingEvents = new List<Event>(),
                    RecentSermons = new List<Sermon>(),
                    DailyVerse = null
                };
                return View(errorViewModel);
            }
        }

        public async Task<IActionResult> Give()
        {
            try
            {
                var viewModel = new HomeViewModel
                {
                    CurrentUser = await _authService.GetCurrentUserAsync(User),
                    UpcomingEvents = await _eventService.GetUpcomingEventsAsync(3) ?? new List<Event>(),
                    RecentSermons = await _sermonService.GetRecentSermonsAsync(2) ?? new List<Sermon>(),
                    DailyVerse = await _bibleService.GetDailyVerseAsync()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Return a default view model if there's an error
                var errorViewModel = new HomeViewModel
                {
                    CurrentUser = null,
                    UpcomingEvents = new List<Event>(),
                    RecentSermons = new List<Sermon>(),
                    DailyVerse = null
                };
                return View(errorViewModel);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}