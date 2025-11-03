using FaithConnect.Web.Models;
using FaithConnect.Web.Models.ViewModels;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace FaithConnect.Web.Services
{
    public interface IAuthService
    {
        Task<(bool success, string message)> RegisterAsync(RegisterModel model);
        Task<(bool success, string message, Models.User? user)> LoginAsync(LoginModel model);
        Task LogoutAsync();
        Task<Models.User?> GetCurrentUserAsync(ClaimsPrincipal userPrincipal);
        Task<bool> CreateDefaultAdminAsync(); // NEW
    }

    public class AuthService : IAuthService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IFirebaseService firebaseService, ILogger<AuthService> logger)
        {
            _firebaseService = firebaseService;
            _logger = logger;
        }

        public async Task<(bool success, string message)> RegisterAsync(RegisterModel model)
        {
            try
            {
                _logger.LogInformation($"Registration attempt for: {model.Email}");

                // Check if user already exists
                var existingUsers = await _firebaseService.GetListAsync<Models.User>("users");
                _logger.LogInformation($"Found {existingUsers?.Count ?? 0} existing users");

                if (existingUsers?.Any(u => u.Email?.ToLower() == model.Email?.ToLower()) == true)
                {
                    _logger.LogWarning($"Registration failed - user already exists: {model.Email}");
                    return (false, "User with this email already exists");
                }

                // Create new user
                var user = new Models.User
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = model.Name,
                    Email = model.Email.ToLower(),
                    JoinDate = DateTime.UtcNow,
                    MembershipStatus = "member",
                    Role = "User" // Default role
                };

                var createSuccess = await _firebaseService.CreateUserAsync(user);

                if (createSuccess)
                {
                    _logger.LogInformation($"Registration successful for: {model.Email}");
                    return (true, "Registration successful");
                }
                else
                {
                    _logger.LogError($"Registration failed - could not create user: {model.Email}");
                    return (false, "Failed to create user in database");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Registration error for {model.Email}: {ex}");
                return (false, $"Registration failed: {ex.Message}");
            }
        }

        public async Task<(bool success, string message, Models.User? user)> LoginAsync(LoginModel model)
        {
            try
            {
                _logger.LogInformation($"Login attempt for: {model.Email}");

                // Get all users from Firebase
                var users = await _firebaseService.GetListAsync<Models.User>("users");

                if (users == null || !users.Any())
                {
                    _logger.LogWarning("No users found in database");
                    return (false, "No users found. Please register first.", null);
                }

                // SPECIAL CASE: Admin credentials
                if (model.Email?.ToLower() == "pastor@gmail.com" && model.Password == "Password1@")
                {
                    _logger.LogInformation("Admin login attempt detected");

                    // Find or create admin user
                    var adminUser = users.FirstOrDefault(u => u.Role == "Admin");
                    if (adminUser == null)
                    {
                        // Create admin user if doesn't exist
                        adminUser = new Models.User
                        {
                            Id = "admin-001",
                            Name = "Senior Pastor",
                            Email = "pastor@faithconnect.com",
                            Role = "Admin",
                            JoinDate = DateTime.UtcNow,
                            MembershipStatus = "admin",
                            ProfileImage = "",
                            Phone = ""
                        };

                        var createSuccess = await _firebaseService.CreateUserAsync(adminUser);
                        if (!createSuccess)
                        {
                            _logger.LogError("Failed to create admin user");
                            return (false, "Failed to create admin user", null);
                        }

                        _logger.LogInformation("Created new admin user");
                    }

                    _logger.LogInformation($"Admin login successful: {adminUser.Name}, Role: {adminUser.Role}");
                    return (true, "Admin login successful", adminUser);
                }

                // Normal user login
                var user = users.FirstOrDefault(u => u.Email?.ToLower() == model.Email?.ToLower());

                if (user != null)
                {
                    _logger.LogInformation($"Login successful: {user.Email}, Role: {user.Role}");
                    return (true, "Login successful", user);
                }

                _logger.LogWarning($"No user found with email: {model.Email}");
                return (false, "Invalid email or password", null);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login error: {ex}");
                return (false, $"Login failed: {ex.Message}", null);
            }
        }

        public Task LogoutAsync()
        {
            return Task.CompletedTask;
        }

        public async Task<Models.User?> GetCurrentUserAsync(ClaimsPrincipal userPrincipal)
        {
            var userId = userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return null;

            return await _firebaseService.GetUserAsync(userId);
        }

        // NEW: Create default admin user
        public async Task<bool> CreateDefaultAdminAsync()
        {
            try
            {
                var users = await _firebaseService.GetListAsync<Models.User>("users");
                var adminExists = users?.Any(u => u.Role == "Admin") == true;

                if (!adminExists)
                {
                    var adminUser = new Models.User
                    {
                        Id = "admin-001",
                        Name = "Senior Pastor",
                        Email = "pastor@gmail.com",
                        Role = "Admin",
                        JoinDate = DateTime.UtcNow,
                        MembershipStatus = "admin",
                        ProfileImage = "",
                        Phone = ""
                    };

                    var success = await _firebaseService.CreateUserAsync(adminUser);
                    _logger.LogInformation(success ? "Default admin user created" : "Failed to create default admin user");
                    return success;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating default admin: {ex.Message}");
                return false;
            }
        }
    }
}