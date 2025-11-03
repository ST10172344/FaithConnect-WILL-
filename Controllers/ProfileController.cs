using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FaithConnect.Web.Services;
using System.Security.Claims;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IDonationService _donationService;

        public ProfileController(IAuthService authService, IDonationService donationService)
        {
            _authService = authService;
            _donationService = donationService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _authService.GetCurrentUserAsync(User);
            var donations = await _donationService.GetUserDonationsAsync(GetCurrentUserId());

            var viewModel = new ProfileViewModel
            {
                User = user,
                Donations = donations
            };

            return View(viewModel);
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }

    public class ProfileViewModel
    {
        public FaithConnect.Web.Models.User? User { get; set; }
        public List<FaithConnect.Web.Models.Donation> Donations { get; set; } = new List<FaithConnect.Web.Models.Donation>();
    }
}