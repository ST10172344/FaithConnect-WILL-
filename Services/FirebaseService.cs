using FaithConnect.Web.Models;
using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Extensions.Logging;

namespace FaithConnect.Web.Services
{
    public interface IFirebaseService
    {
        Task<bool> CreateUserAsync(Models.User user);
        Task<Models.User?> GetUserAsync(string userId);
        Task<bool> UpdateUserAsync(Models.User user);
        Task<List<T>> GetListAsync<T>(string path) where T : class;
        Task<T?> GetAsync<T>(string path) where T : class;
        Task<string> PushAsync<T>(string path, T data) where T : class;
        Task UpdateAsync<T>(string path, T data) where T : class;
        Task DeleteAsync(string path);
    }

    public class FirebaseService : IFirebaseService
    {
        private readonly FirebaseClient _firebase;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FirebaseService> _logger;

        public FirebaseService(IConfiguration configuration, ILogger<FirebaseService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            var databaseUrl = _configuration["Firebase:DatabaseURL"];

            if (string.IsNullOrEmpty(databaseUrl))
            {
                throw new ArgumentException("Firebase DatabaseURL is not configured");
            }

            _logger.LogInformation($"Initializing Firebase with URL: {databaseUrl}");

            _firebase = new FirebaseClient(databaseUrl);
        }

        public async Task<bool> CreateUserAsync(Models.User user)
        {
            try
            {
                await _firebase
                    .Child("users")
                    .Child(user.Id)
                    .PutAsync(user);
                _logger.LogInformation($"User created successfully: {user.Email}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating user {user.Email}: {ex.Message}");
                return false;
            }
        }

        public async Task<Models.User?> GetUserAsync(string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                    return null;

                return await _firebase
                    .Child("users")
                    .Child(userId)
                    .OnceSingleAsync<Models.User>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user {userId}: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateUserAsync(Models.User user)
        {
            try
            {
                await _firebase
                    .Child("users")
                    .Child(user.Id)
                    .PutAsync(user);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating user: {ex.Message}");
                return false;
            }
        }

        public async Task<List<T>> GetListAsync<T>(string path) where T : class
        {
            try
            {
                var result = await _firebase
                    .Child(path)
                    .OnceAsync<object>();

                var list = new List<T>();

                foreach (var item in result)
                {
                    try
                    {
                        // Convert the Firebase response to our model type
                        var json = Newtonsoft.Json.JsonConvert.SerializeObject(item.Object);

                        // Use custom settings to handle date parsing
                        var settings = new Newtonsoft.Json.JsonSerializerSettings
                        {
                            DateParseHandling = Newtonsoft.Json.DateParseHandling.None,
                            MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore,
                            NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
                        };

                        var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json, settings);

                        if (obj != null)
                        {
                            if (obj is BaseModel baseItem)
                            {
                                baseItem.Id = item.Key;
                            }
                            list.Add(obj);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Error parsing item {item.Key} from {path}: {ex.Message}");

                        // Try manual parsing for User objects
                        if (typeof(T) == typeof(User))
                        {
                            try
                            {
                                var user = ManualParseUser(item.Object, item.Key);
                                if (user != null)
                                {
                                    list.Add(user as T);
                                }
                            }
                            catch (Exception ex2)
                            {
                                _logger.LogError($"Manual parsing failed for user {item.Key}: {ex2.Message}");
                            }
                        }
                    }
                }

                _logger.LogInformation($"Successfully retrieved {list.Count} items from {path}");
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting list from {path}: {ex.Message}");
                return new List<T>();
            }
        }

        // Manual parsing for User objects to handle date issues
        private User ManualParseUser(object firebaseObject, string key)
        {
            try
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(firebaseObject);
                var dict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

                var user = new User
                {
                    Id = key,
                    Name = dict.ContainsKey("Name") ? dict["Name"]?.ToString() ?? "Unknown" : "Unknown",
                    Email = dict.ContainsKey("Email") ? dict["Email"]?.ToString() ?? "" : "",
                    ProfileImage = dict.ContainsKey("ProfileImage") ? dict["ProfileImage"]?.ToString() ?? "" : "",
                    MembershipStatus = dict.ContainsKey("MembershipStatus") ? dict["MembershipStatus"]?.ToString() ?? "member" : "member",
                    Phone = dict.ContainsKey("Phone") ? dict["Phone"]?.ToString() ?? "" : "",
                    Role = dict.ContainsKey("Role") ? dict["Role"]?.ToString() ?? "User" : "User"
                };

                // Handle JoinDate carefully
                if (dict.ContainsKey("JoinDate"))
                {
                    var joinDateValue = dict["JoinDate"];
                    if (joinDateValue is string joinDateStr && DateTime.TryParse(joinDateStr, out DateTime joinDate))
                    {
                        user.JoinDate = joinDate;
                    }
                    else
                    {
                        user.JoinDate = DateTime.UtcNow;
                    }
                }
                else
                {
                    user.JoinDate = DateTime.UtcNow;
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Manual user parsing failed for {key}: {ex.Message}");
                return null;
            }
        }

        public async Task<T?> GetAsync<T>(string path) where T : class
        {
            try
            {
                return await _firebase
                    .Child(path)
                    .OnceSingleAsync<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting item from {path}: {ex.Message}");
                return null;
            }
        }

        public async Task<string> PushAsync<T>(string path, T data) where T : class
        {
            try
            {
                var result = await _firebase
                    .Child(path)
                    .PostAsync(data);
                return result.Key;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error pushing to {path}: {ex.Message}");
                return string.Empty;
            }
        }

        public async Task UpdateAsync<T>(string path, T data) where T : class
        {
            try
            {
                await _firebase
                    .Child(path)
                    .PutAsync(data);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating {path}: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(string path)
        {
            try
            {
                await _firebase
                    .Child(path)
                    .DeleteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {path}: {ex.Message}");
                throw;
            }
        }
    }
}