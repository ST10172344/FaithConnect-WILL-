using FaithConnect.Web.Models.ViewModels;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class PrayerController : Controller
    {
        private readonly IPrayerService _prayerService;

        public PrayerController(IPrayerService prayerService)
        {
            _prayerService = prayerService;
        }

        public async Task<IActionResult> Index(int tab = 0)
        {
            var userId = GetCurrentUserId();
            var viewModel = new PrayerViewModel
            {
                CommunityPrayers = await _prayerService.GetPublicPrayersAsync(),
                MyPrayers = await _prayerService.GetMyPrayersAsync(userId),
                SelectedTab = tab
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitPrayer(PrayerSubmissionModel model)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = new PrayerViewModel
                {
                    CommunityPrayers = await _prayerService.GetPublicPrayersAsync(),
                    MyPrayers = await _prayerService.GetMyPrayersAsync(GetCurrentUserId()),
                    SelectedTab = 1,
                    NewPrayer = model
                };
                return View("Index", viewModel);
            }

            var userId = GetCurrentUserId();
            var userName = User.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

            var success = await _prayerService.SubmitPrayerAsync(userId, userName, model.Content, model.IsAnonymous);

            if (success)
            {
                TempData["SuccessMessage"] = "Prayer request submitted successfully! Our community will pray for you.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to submit prayer request. Please try again.";
            }

            return RedirectToAction("Index", new { tab = 1 });
        }

        [HttpPost]
        public async Task<IActionResult> PrayForRequest(string prayerId)
        {
            var success = await _prayerService.PrayForRequestAsync(prayerId);

            if (success)
            {
                TempData["SuccessMessage"] = "Thank you for praying!";
            }

            return RedirectToAction("Index");
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }
}