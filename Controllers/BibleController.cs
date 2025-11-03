using FaithConnect.Web.Models;
using FaithConnect.Web.Models.ViewModels;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class BibleController : Controller
    {
        private readonly IBibleService _bibleService;

        public BibleController(IBibleService bibleService)
        {
            _bibleService = bibleService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var viewModel = new BibleViewModel
                {
                    DailyVerse = await _bibleService.GetDailyVerseAsync(),
                    ReadingPlans = await _bibleService.GetReadingPlansAsync() ?? new List<ReadingPlan>(),
                    Bookmarks = await _bibleService.GetBookmarksAsync(GetCurrentUserId()) ?? new List<BibleVerse>()
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                // Return default view model on error
                var errorViewModel = new BibleViewModel
                {
                    DailyVerse = null,
                    ReadingPlans = new List<ReadingPlan>(),
                    Bookmarks = new List<BibleVerse>()
                };
                return View(errorViewModel);
            }
        }

        [HttpPost]
        public async Task<IActionResult> BookmarkVerse(string verseId)
        {
            var userId = GetCurrentUserId();
            var success = await _bibleService.BookmarkVerseAsync(userId, verseId);

            if (success)
            {
                TempData["SuccessMessage"] = "Verse bookmarked successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to bookmark verse.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> StartReadingPlan(string planId)
        {
            var userId = GetCurrentUserId();
            var success = await _bibleService.StartReadingPlanAsync(userId, planId);

            if (success)
            {
                TempData["SuccessMessage"] = "Reading plan started successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to start reading plan.";
            }

            return RedirectToAction("Index");
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }
}