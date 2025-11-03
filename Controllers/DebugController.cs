using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Firebase.Database;
using Firebase.Database.Query;

namespace FaithConnect.Web.Controllers
{
    public class DebugController : Controller
    {
        private readonly IFirebaseService _firebaseService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DebugController> _logger;

        public DebugController(IFirebaseService firebaseService, IConfiguration configuration, ILogger<DebugController> logger)
        {
            _firebaseService = firebaseService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var results = new List<string>();

            try
            {
                // 1. Check configuration
                var databaseUrl = _configuration["Firebase:DatabaseURL"];
                results.Add($"1. DatabaseURL: {databaseUrl}");

                if (string.IsNullOrEmpty(databaseUrl))
                {
                    results.Add("❌ ERROR: DatabaseURL is empty");
                    return View("DebugResults", results);
                }

                // 2. Test direct Firebase connection
                results.Add("2. Testing direct Firebase connection...");
                var firebase = new FirebaseClient(databaseUrl);

                try
                {
                    var testData = new { message = "test", timestamp = DateTime.UtcNow };
                    var testResult = await firebase
                        .Child("connection_test")
                        .PostAsync(testData);

                    results.Add($"✅ Direct connection successful - Test record ID: {testResult.Key}");

                    // Clean up
                    await firebase
                        .Child("connection_test")
                        .Child(testResult.Key)
                        .DeleteAsync();
                }
                catch (Exception ex)
                {
                    results.Add($"❌ Direct connection failed: {ex.Message}");
                }

                // 3. Test our FirebaseService
                results.Add("3. Testing FirebaseService...");
                try
                {
                    var testUsers = await _firebaseService.GetListAsync<Models.User>("users");
                    results.Add($"✅ FirebaseService works - Found {testUsers?.Count ?? 0} users");
                }
                catch (Exception ex)
                {
                    results.Add($"❌ FirebaseService failed: {ex.Message}");
                }

                // 4. Check if we can write data
                results.Add("4. Testing data write...");
                try
                {
                    var testUser = new Models.User
                    {
                        Id = "debug-test-user",
                        Name = "Debug User",
                        Email = "debug@test.com",
                        JoinDate = DateTime.UtcNow
                    };

                    var writeSuccess = await _firebaseService.CreateUserAsync(testUser);
                    if (writeSuccess)
                    {
                        results.Add("✅ Data write successful");

                        // Try to read it back
                        var readUser = await _firebaseService.GetUserAsync("debug-test-user");
                        if (readUser != null)
                        {
                            results.Add("✅ Data read back successful");

                            // Clean up
                            await _firebaseService.DeleteAsync("users/debug-test-user");
                        }
                        else
                        {
                            results.Add("❌ Could not read data back");
                        }
                    }
                    else
                    {
                        results.Add("❌ Data write failed");
                    }
                }
                catch (Exception ex)
                {
                    results.Add($"❌ Data write test failed: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                results.Add($"❌ Overall debug failed: {ex.Message}");
                results.Add($"Stack: {ex.StackTrace}");
            }

            return View("DebugResults", results);
        }

        public async Task<IActionResult> TestWrite()
        {
            try
            {
                var testUser = new Models.User
                {
                    Id = "write-test-" + Guid.NewGuid().ToString(),
                    Name = "Write Test User",
                    Email = "writetest@example.com",
                    JoinDate = DateTime.UtcNow
                };

                var success = await _firebaseService.CreateUserAsync(testUser);
                var users = await _firebaseService.GetListAsync<Models.User>("users");

                return Json(new
                {
                    WriteSuccess = success,
                    TestUserId = testUser.Id,
                    AllUsers = users,
                    UserCount = users?.Count ?? 0,
                    Message = success ? "Write test successful" : "Write test failed"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = true,
                    Message = ex.Message,
                    Details = ex.ToString()
                });
            }
        }

        public async Task<IActionResult> CheckUsers()
        {
            try
            {
                var users = await _firebaseService.GetListAsync<Models.User>("users");
                return Json(new
                {
                    Success = true,
                    UserCount = users?.Count ?? 0,
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Success = false,
                    Error = ex.Message,
                    Details = ex.ToString()
                });
            }
        }
    }
}