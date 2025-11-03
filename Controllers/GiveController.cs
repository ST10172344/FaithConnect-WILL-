using FaithConnect.Web.Models.ViewModels;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class GiveController : Controller
    {
        private readonly IDonationService _donationService;

        public GiveController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var viewModel = new GiveViewModel
            {
                Donations = await _donationService.GetUserDonationsAsync(userId)
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessDonation(DonationModel model)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = new GiveViewModel
                {
                    Donations = await _donationService.GetUserDonationsAsync(GetCurrentUserId())
                };
                return View("Index", viewModel);
            }

            var userId = GetCurrentUserId();
            var success = await _donationService.ProcessDonationAsync(userId, model.Amount, model.Purpose);

            if (success)
            {
                TempData["SuccessMessage"] = "Thank you for your generous donation! God bless you.";
                return RedirectToAction("Success");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to process donation. Please try again.";
                return RedirectToAction("Index");
            }
        }

        public IActionResult Success()
        {
            return View();
        }

        public async Task<IActionResult> History()
        {
            var userId = GetCurrentUserId();
            var donations = await _donationService.GetUserDonationsAsync(userId);

            return View(donations);
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }
}