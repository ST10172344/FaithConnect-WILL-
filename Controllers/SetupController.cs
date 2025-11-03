using Microsoft.AspNetCore.Mvc;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace FaithConnect.Web.Controllers
{
    [AllowAnonymous]
    public class SetupController : Controller
    {
        private readonly IFirebaseService _firebaseService;

        public SetupController(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public IActionResult CreateAdmin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdminUser()
        {
            try
            {
                // Check if admin already exists
                var users = await _firebaseService.GetListAsync<Models.User>("users");
                var adminExists = users?.Any(u => u.Role == "Admin") == true;

                if (adminExists)
                {
                    TempData["InfoMessage"] = "Admin user already exists. You can login with: pastor@gmail.com / Password1@";
                    return RedirectToAction("Login", "Auth");
                }

                // Create admin user
                var adminUser = new Models.User
                {
                    Id = "admin-001",
                    Name = "Senior Pastor",
                    Email = "pastor@gmail.com", // Updated email
                    Role = "Admin",
                    JoinDate = DateTime.UtcNow,
                    MembershipStatus = "admin",
                    ProfileImage = "",
                    Phone = ""
                };

                var success = await _firebaseService.CreateUserAsync(adminUser);
                if (success)
                {
                    TempData["SuccessMessage"] = "Admin user created successfully! You can now login with: pastor@gmail.com / Password1@";
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create admin user.";
                    return View("CreateAdmin");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return View("CreateAdmin");
            }
        }
    }
}