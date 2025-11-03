using FaithConnect.Web.Models;

namespace FaithConnect.Web.Services
{
    public interface IPrayerService
    {
        Task<List<Prayer>> GetPublicPrayersAsync();
        Task<List<Prayer>> GetMyPrayersAsync(string userId);
        Task<bool> SubmitPrayerAsync(string userId, string userName, string content, bool isAnonymous);
        Task<bool> PrayForRequestAsync(string prayerId);
    }

    public class PrayerService : IPrayerService
    {
        private readonly IFirebaseService _firebaseService;

        public PrayerService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<List<Prayer>> GetPublicPrayersAsync()
        {
            var prayers = await _firebaseService.GetListAsync<Prayer>("prayers");
            return prayers.Where(p => p.Status == "approved")
                         .OrderByDescending(p => p.Timestamp)
                         .ToList();
        }

        public async Task<List<Prayer>> GetMyPrayersAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return new List<Prayer>();

            var prayers = await _firebaseService.GetListAsync<Prayer>("prayers");
            return prayers.Where(p => p.UserId == userId)
                         .OrderByDescending(p => p.Timestamp)
                         .ToList();
        }

        public async Task<bool> SubmitPrayerAsync(string userId, string userName, string content, bool isAnonymous)
        {
            try
            {
                var prayer = new Prayer
                {
                    UserId = userId,
                    UserName = isAnonymous ? "Anonymous" : userName,
                    Content = content,
                    IsAnonymous = isAnonymous,
                    Status = "pending", // Would need approval in real app
                    PrayerCount = 0,
                    Timestamp = DateTime.UtcNow
                };

                await _firebaseService.PushAsync("prayers", prayer);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> PrayForRequestAsync(string prayerId)
        {
            try
            {
                var prayer = await _firebaseService.GetAsync<Prayer>($"prayers/{prayerId}");
                if (prayer != null)
                {
                    prayer.PrayerCount++;
                    await _firebaseService.UpdateAsync($"prayers/{prayerId}", prayer);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}