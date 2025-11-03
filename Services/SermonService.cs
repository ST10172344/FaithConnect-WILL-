using FaithConnect.Web.Models;

namespace FaithConnect.Web.Services
{
    public interface ISermonService
    {
        Task<List<Sermon>> GetAllSermonsAsync();
        Task<List<Sermon>> GetRecentSermonsAsync(int count = 3);
        Task<Sermon?> GetFeaturedSermonAsync();
        Task<Sermon?> GetSermonAsync(string sermonId);
        Task<bool> CreateSermonAsync(Sermon sermon);
        Task<bool> UpdateSermonAsync(Sermon sermon);
        Task<bool> DeleteSermonAsync(string sermonId);
        Task<bool> IncrementViewCountAsync(string sermonId);
    }

    public class SermonService : ISermonService
    {
        private readonly IFirebaseService _firebaseService;

        public SermonService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<List<Sermon>> GetAllSermonsAsync()
        {
            var sermons = await _firebaseService.GetListAsync<Sermon>("sermons");

            if (!sermons.Any())
            {
                sermons = CreateDemoSermons();
            }

            return sermons.OrderByDescending(s => s.Date).ToList();
        }

        public async Task<List<Sermon>> GetRecentSermonsAsync(int count = 3)
        {
            var sermons = await GetAllSermonsAsync();
            return sermons.Take(count).ToList();
        }

        public async Task<Sermon?> GetFeaturedSermonAsync()
        {
            var sermons = await GetAllSermonsAsync();
            return sermons.FirstOrDefault();
        }

        public async Task<Sermon?> GetSermonAsync(string sermonId)
        {
            return await _firebaseService.GetAsync<Sermon>($"sermons/{sermonId}");
        }

        public async Task<bool> CreateSermonAsync(Sermon sermon)
        {
            try
            {
                sermon.Id = Guid.NewGuid().ToString();
                await _firebaseService.PushAsync("sermons", sermon);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateSermonAsync(Sermon sermon)
        {
            try
            {
                await _firebaseService.UpdateAsync($"sermons/{sermon.Id}", sermon);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteSermonAsync(string sermonId)
        {
            try
            {
                await _firebaseService.DeleteAsync($"sermons/{sermonId}");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> IncrementViewCountAsync(string sermonId)
        {
            try
            {
                var sermon = await GetSermonAsync(sermonId);
                if (sermon != null)
                {
                    sermon.ViewCount++;
                    await UpdateSermonAsync(sermon);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private List<Sermon> CreateDemoSermons()
        {
            return new List<Sermon>
            {
                new Sermon
                {
                    Id = "1",
                    Title = "The Power of Faith",
                    Preacher = "Pastor John Smith",
                    Date = DateTime.UtcNow.AddDays(-7),
                    Description = "Discover how faith can move mountains in your life and bring you closer to God's purpose. Learn practical steps to strengthen your faith in challenging times.",
                    Duration = "45:30",
                    Series = "Faith Foundations",
                    YouTubeVideoId = "039hqNGVUJk",
                    VideoUrl = "https://youtu.be/039hqNGVUJk",
                    ThumbnailUrl = "https://img.youtube.com/vi/039hqNGVUJk/hqdefault.jpg",
                    ViewCount = 2150
                },
                new Sermon
                {
                    Id = "2",
                    Title = "Overcoming Fear with God's Love",
                    Preacher = "Pastor Sarah Johnson",
                    Date = DateTime.UtcNow.AddDays(-14),
                    Description = "Learn how to overcome fear and anxiety through the perfect love of God. This message will transform how you face life's challenges.",
                    Duration = "52:15",
                    Series = "Victorious Living",
                    YouTubeVideoId = "8IyrBK9lzqg",
                    VideoUrl = "https://youtu.be/8IyrBK9lzqg",
                    ThumbnailUrl = "https://img.youtube.com/vi/8IyrBK9lzqg/hqdefault.jpg",
                    ViewCount = 1875
                },
                new Sermon
                {
                    Id = "3",
                    Title = "Sunday Morning Worship Service",
                    Preacher = "Pastor Michael Chen",
                    Date = DateTime.UtcNow.AddDays(-1),
                    Description = "Join us for our complete Sunday worship service featuring powerful worship, communion, and an inspiring message about God's grace.",
                    Duration = "1:28:45",
                    Series = "Weekly Worship",
                    YouTubeVideoId = "9D-h0sQsFl4",
                    VideoUrl = "https://www.youtube.com/live/9D-h0sQsFl4",
                    ThumbnailUrl = "https://img.youtube.com/vi/9D-h0sQsFl4/hqdefault.jpg",
                    ViewCount = 3420
                },
                new Sermon
                {
                    Id = "4",
                    Title = "The Prodigal Son: A Story of Grace",
                    Preacher = "Pastor John Smith",
                    Date = DateTime.UtcNow.AddDays(-21),
                    Description = "Dive deep into the parable of the Prodigal Son and discover the depth of God's unconditional love and forgiveness for all who return to Him.",
                    Duration = "38:20",
                    Series = "Parables of Jesus",
                    YouTubeVideoId = "039hqNGVUJk",
                    VideoUrl = "https://youtu.be/039hqNGVUJk",
                    ThumbnailUrl = "https://img.youtube.com/vi/039hqNGVUJk/hqdefault.jpg",
                    ViewCount = 1290
                },
                new Sermon
                {
                    Id = "5",
                    Title = "Finding Peace in Turbulent Times",
                    Preacher = "Pastor Sarah Johnson",
                    Date = DateTime.UtcNow.AddDays(-28),
                    Description = "In a world full of chaos and uncertainty, learn how to find the peace that surpasses all understanding through Christ Jesus.",
                    Duration = "47:55",
                    Series = "Victorious Living",
                    YouTubeVideoId = "8IyrBK9lzqg",
                    VideoUrl = "https://youtu.be/8IyrBK9lzqg",
                    ThumbnailUrl = "https://img.youtube.com/vi/8IyrBK9lzqg/hqdefault.jpg",
                    ViewCount = 1980
                },
                new Sermon
                {
                    Id = "6",
                    Title = "The Armor of God",
                    Preacher = "Pastor Michael Chen",
                    Date = DateTime.UtcNow.AddDays(-35),
                    Description = "Learn how to put on the full armor of God to stand against spiritual attacks and live victoriously in your Christian walk.",
                    Duration = "55:10",
                    Series = "Spiritual Warfare",
                    YouTubeVideoId = "9D-h0sQsFl4",
                    VideoUrl = "https://www.youtube.com/live/9D-h0sQsFl4",
                    ThumbnailUrl = "https://img.youtube.com/vi/9D-h0sQsFl4/hqdefault.jpg",
                    ViewCount = 2765
                },
                new Sermon
                {
                    Id = "7",
                    Title = "Walking in the Spirit",
                    Preacher = "Pastor John Smith",
                    Date = DateTime.UtcNow.AddDays(-42),
                    Description = "Discover what it truly means to walk in the Spirit and how to be led by God in your daily decisions and relationships.",
                    Duration = "41:25",
                    Series = "Faith Foundations",
                    YouTubeVideoId = "039hqNGVUJk",
                    VideoUrl = "https://youtu.be/039hqNGVUJk",
                    ThumbnailUrl = "https://img.youtube.com/vi/039hqNGVUJk/hqdefault.jpg",
                    ViewCount = 1630
                },
                new Sermon
                {
                    Id = "8",
                    Title = "The Power of Prayer",
                    Preacher = "Pastor Sarah Johnson",
                    Date = DateTime.UtcNow.AddDays(-49),
                    Description = "Unlock the transformative power of prayer in your life. Learn practical prayer principles that will deepen your relationship with God.",
                    Duration = "49:40",
                    Series = "Spiritual Disciplines",
                    YouTubeVideoId = "8IyrBK9lzqg",
                    VideoUrl = "https://youtu.be/8IyrBK9lzqg",
                    ThumbnailUrl = "https://img.youtube.com/vi/8IyrBK9lzqg/hqdefault.jpg",
                    ViewCount = 2245
                },
                new Sermon
                {
                    Id = "9",
                    Title = "Christmas Eve Candlelight Service",
                    Preacher = "Pastor Michael Chen",
                    Date = DateTime.UtcNow.AddDays(-56),
                    Description = "Celebrate the birth of our Savior in this special Christmas Eve service featuring carols, candlelight, and the Christmas story.",
                    Duration = "1:15:30",
                    Series = "Holiday Services",
                    YouTubeVideoId = "9D-h0sQsFl4",
                    VideoUrl = "https://www.youtube.com/live/9D-h0sQsFl4",
                    ThumbnailUrl = "https://img.youtube.com/vi/9D-h0sQsFl4/hqdefault.jpg",
                    ViewCount = 4310
                },
                new Sermon
                {
                    Id = "10",
                    Title = "New Year, New Beginnings",
                    Preacher = "Pastor John Smith",
                    Date = DateTime.UtcNow.AddDays(-63),
                    Description = "Start the new year with biblical principles for success and spiritual growth. Learn how to set God-honoring goals for the coming year.",
                    Duration = "53:15",
                    Series = "New Beginnings",
                    YouTubeVideoId = "039hqNGVUJk",
                    VideoUrl = "https://youtu.be/039hqNGVUJk",
                    ThumbnailUrl = "https://img.youtube.com/vi/039hqNGVUJk/hqdefault.jpg",
                    ViewCount = 2980
                }
            };
        }
    }
}