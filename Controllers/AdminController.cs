using Microsoft.AspNetCore.Mvc;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace FaithConnect.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IAuthService _authService;

        public AdminController(IFirebaseService firebaseService, IAuthService authService)
        {
            _firebaseService = firebaseService;
            _authService = authService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var users = await _firebaseService.GetListAsync<Models.User>("users");
            var sermons = await _firebaseService.GetListAsync<Models.Sermon>("sermons");
            var events = await _firebaseService.GetListAsync<Models.Event>("events");
            var prayers = await _firebaseService.GetListAsync<Models.Prayer>("prayers");

            var viewModel = new AdminDashboardViewModel
            {
                TotalUsers = users?.Count ?? 0,
                TotalSermons = sermons?.Count ?? 0,
                TotalEvents = events?.Count ?? 0,
                TotalPrayers = prayers?.Count ?? 0,
                RecentUsers = users?.Take(5).ToList() ?? new List<Models.User>(),
                RecentSermons = sermons?.Take(5).ToList() ?? new List<Models.Sermon>()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _firebaseService.GetListAsync<Models.User>("users");
            return View(users ?? new List<Models.User>());
        }

        // EDIT USER - GET
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _firebaseService.GetAsync<Models.User>($"users/{id}");
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Users");
            }
            return View(user);
        }

        // EDIT USER - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(Models.User user)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _firebaseService.UpdateAsync($"users/{user.Id}", user);
                    TempData["SuccessMessage"] = "User updated successfully!";
                    return RedirectToAction("Users");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Failed to update user: {ex.Message}";
                }
            }
            return View(user);
        }

        // DELETE USER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                // Prevent admin from deleting themselves
                var currentUser = await _authService.GetCurrentUserAsync(User);
                if (currentUser?.Id == id)
                {
                    TempData["ErrorMessage"] = "You cannot delete your own account.";
                    return RedirectToAction("Users");
                }

                await _firebaseService.DeleteAsync($"users/{id}");
                TempData["SuccessMessage"] = "User deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting user: {ex.Message}";
            }
            return RedirectToAction("Users");
        }

        // UPDATE USER ROLE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(string userId, string role)
        {
            try
            {
                var user = await _firebaseService.GetAsync<Models.User>($"users/{userId}");
                if (user != null)
                {
                    user.Role = role;
                    await _firebaseService.UpdateAsync($"users/{userId}", user);
                    TempData["SuccessMessage"] = $"User role updated to {role}!";
                }
                else
                {
                    TempData["ErrorMessage"] = "User not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to update user role: {ex.Message}";
            }
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Sermons()
        {
            var sermons = await _firebaseService.GetListAsync<Models.Sermon>("sermons");
            return View(sermons ?? new List<Models.Sermon>());
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalSermons { get; set; }
        public int TotalEvents { get; set; }
        public int TotalPrayers { get; set; }
        public List<Models.User> RecentUsers { get; set; } = new List<Models.User>();
        public List<Models.Sermon> RecentSermons { get; set; } = new List<Models.Sermon>();
    }
}