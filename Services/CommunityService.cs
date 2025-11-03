using FaithConnect.Web.Models;

namespace FaithConnect.Web.Services
{
    public interface ICommunityService
    {
        Task<List<CommunityPost>> GetPostsAsync();
        Task<bool> CreatePostAsync(string userId, string userName, string content, string type);
        Task<bool> LikePostAsync(string postId, string userId);
        Task<bool> SharePostAsync(string postId);
    }

    public class CommunityService : ICommunityService
    {
        private readonly IFirebaseService _firebaseService;

        public CommunityService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<List<CommunityPost>> GetPostsAsync()
        {
            var posts = await _firebaseService.GetListAsync<CommunityPost>("community_posts");

            if (!posts.Any())
            {
                posts = CreateDemoPosts();
            }

            return posts.OrderByDescending(p => p.Timestamp).ToList();
        }

        public async Task<bool> CreatePostAsync(string userId, string userName, string content, string type)
        {
            try
            {
                var post = new CommunityPost
                {
                    UserId = userId,
                    UserName = userName,
                    Content = content,
                    Type = type,
                    Timestamp = DateTime.UtcNow,
                    Likes = 0,
                    Comments = new List<string>()
                };

                await _firebaseService.PushAsync("community_posts", post);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> LikePostAsync(string postId, string userId)
        {
            try
            {
                var post = await _firebaseService.GetAsync<CommunityPost>($"community_posts/{postId}");
                if (post != null)
                {
                    post.Likes++;
                    await _firebaseService.UpdateAsync($"community_posts/{postId}", post);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SharePostAsync(string postId)
        {
            // Implementation for sharing post
            // This could track shares or integrate with social media
            return true;
        }

        private List<CommunityPost> CreateDemoPosts()
        {
            return new List<CommunityPost>
            {
                new CommunityPost
                {
                    Id = "1",
                    UserId = "user1",
                    UserName = "Sarah Johnson",
                    Content = "So grateful for our church community! Yesterday's service really spoke to my heart. The message about forgiveness was exactly what I needed to hear. 🙏",
                    Timestamp = DateTime.UtcNow.AddHours(-2),
                    Likes = 12,
                    Type = "testimony"
                },
                new CommunityPost
                {
                    Id = "2",
                    UserId = "user2",
                    UserName = "Mike Chen",
                    Content = "Looking for prayer warriors! My mother is going through surgery tomorrow. Would appreciate your prayers for the doctors and her recovery. ❤️",
                    Timestamp = DateTime.UtcNow.AddHours(-5),
                    Likes = 25,
                    Type = "prayer"
                },
                new CommunityPost
                {
                    Id = "3",
                    UserId = "user3",
                    UserName = "Pastor John",
                    Content = "Reminder: Bible study group meets tonight at 7 PM in the fellowship hall. We'll be studying James chapter 1. Bring your Bibles and a friend! 📖",
                    Timestamp = DateTime.UtcNow.AddDays(-1),
                    Likes = 8,
                    Type = "announcement"
                }
            };
        }
    }
}