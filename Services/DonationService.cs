using FaithConnect.Web.Models;

namespace FaithConnect.Web.Services
{
    public interface IDonationService
    {
        Task<List<Donation>> GetUserDonationsAsync(string userId);
        Task<bool> ProcessDonationAsync(string userId, double amount, string purpose);
    }

    public class DonationService : IDonationService
    {
        private readonly IFirebaseService _firebaseService;

        public DonationService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<List<Donation>> GetUserDonationsAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return new List<Donation>();

            var donations = await _firebaseService.GetListAsync<Donation>("donations");
            return donations.Where(d => d.UserId == userId)
                          .OrderByDescending(d => d.Timestamp)
                          .ToList();
        }

        public async Task<bool> ProcessDonationAsync(string userId, double amount, string purpose)
        {
            try
            {
                var donation = new Donation
                {
                    UserId = userId,
                    Amount = amount,
                    Purpose = purpose,
                    Timestamp = DateTime.UtcNow,
                    Status = "completed",
                    TransactionId = $"txn_{DateTime.UtcNow.Ticks}"
                };

                await _firebaseService.PushAsync("donations", donation);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}