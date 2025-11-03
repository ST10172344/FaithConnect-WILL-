using FaithConnect.Web.Models;
using FaithConnect.Web.Models.ViewModels;
using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Web;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class SermonsController : Controller
    {
        private readonly ISermonService _sermonService;
        private readonly List<string> _sampleVideoIds = new List<string>
        {
            "jQOX-ZK7o8c", // Elevation Church - Something Bigger Than Fear
            "sO6eYdnU5qM", // Hillsong Church - Cornerstone
            "x-tb9gXeNcQ", // Life.Church - How to Handle Stress
            "7d6m-4Z2V2s", // Bethel Church - The Power of Communion
            "9L5b3z9wJ2c", // TD Jakes - The Potter's House
            "m4R3gV5J2v8", // Joyce Meyer - Enjoying Everyday Life
            "pR2e3n7V8sM", // Elevation Worship - Graves Into Gardens
            "kL9w3z5mJ8c", // Hillsong United - Oceans
            "xV4n9w8L2pM", // Bethel Music - No Longer Slaves
            "bN7d5m9vL8c"  // Life.Church - How to Study the Bible
        };

        private readonly List<string> _spiritualTopics = new List<string>
        {
            "Sunday Morning Worship Service",
            "The Power of Faith",
            "Overcoming Fear with God's Love",
            "The Prodigal Son: A Story of Grace",
            "Finding Peace in Turbulent Times",
            "The Armor of God",
            "Walking in the Spirit",
            "The Power of Prayer",
            "Christmas Eve Candlelight Service",
            "Living with Purpose"
        };

        private readonly List<string> _preachers = new List<string>
        {
            "Pastor Michael Chen",
            "Pastor John Smith",
            "Pastor Sarah Johnson",
            "Pastor John Smith",
            "Pastor Sarah Johnson",
            "Pastor Michael Chen",
            "Pastor John Smith",
            "Pastor Sarah Johnson",
            "Pastor Michael Chen",
            "Pastor John Smith"
        };

        private readonly List<string> _series = new List<string>
        {
            "Weekly Worship",
            "Faith Foundations",
            "Victorious Living",
            "Parables of Jesus",
            "Victorious Living",
            "Spiritual Warfare",
            "Faith Foundations",
            "Spiritual Disciplines",
            "Holiday Services",
            "Faith Foundations"
        };

        public SermonsController(ISermonService sermonService)
        {
            _sermonService = sermonService;
        }

        public async Task<IActionResult> Index(string filter = "All")
        {
            try
            {
                var sermons = await _sermonService.GetAllSermonsAsync();

                // If no sermons exist, create sample data
                if (!sermons.Any())
                {
                    sermons = await CreateSampleSermonsAsync();
                }

                // Apply filters
                sermons = filter switch
                {
                    "Recent" => sermons.OrderByDescending(s => s.Date).Take(10).ToList(),
                    "Popular" => sermons.OrderByDescending(s => s.ViewCount).Take(10).ToList(),
                    "Series" => sermons.Where(s => !string.IsNullOrEmpty(s.Series))
                                      .GroupBy(s => s.Series)
                                      .Select(g => g.First())
                                      .ToList(),
                    _ => sermons
                };

                var viewModel = new SermonsViewModel
                {
                    Sermons = sermons,
                    FeaturedSermon = await _sermonService.GetFeaturedSermonAsync() ?? sermons.FirstOrDefault(),
                    SelectedFilter = filter
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error in Sermons Index: {ex.Message}");

                var errorViewModel = new SermonsViewModel
                {
                    Sermons = new List<Sermon>(),
                    FeaturedSermon = null,
                    SelectedFilter = filter
                };
                return View(errorViewModel);
            }
        }

        // Watch sermon with YouTube player
        public async Task<IActionResult> Watch(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                var sermon = await _sermonService.GetSermonAsync(id);
                if (sermon == null)
                {
                    return NotFound();
                }

                // Increment view count
                await _sermonService.IncrementViewCountAsync(id);

                // If no YouTube video ID, use a sample one
                if (string.IsNullOrEmpty(sermon.YouTubeVideoId))
                {
                    var random = new Random();
                    sermon.YouTubeVideoId = _sampleVideoIds[random.Next(_sampleVideoIds.Count)];
                }

                return View(sermon);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Sermons Watch: {ex.Message}");
                TempData["ErrorMessage"] = "Error loading sermon. Please try again.";
                return RedirectToAction("Index");
            }
        }

        // Add sermon form
        [Authorize(Roles = "Admin,Pastor")]
        public IActionResult Add()
        {
            // Pre-fill with sample data for easier testing
            var sermon = new Sermon
            {
                Title = "Sunday Morning Worship Service",
                Preacher = "Pastor Michael Chen",
                Description = "Join us for our complete Sunday worship service featuring powerful worship, communion, and an inspiring message about God's grace.",
                Duration = "1:15:30",
                Series = "Weekly Worship",
                VideoUrl = "https://www.youtube.com/watch?v=jQOX-ZK7o8c"
            };
            return View(sermon);
        }

        // Create sermon
        [HttpPost]
        [Authorize(Roles = "Admin,Pastor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Sermon sermon)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Extract YouTube video ID from URL
                    if (!string.IsNullOrEmpty(sermon.VideoUrl))
                    {
                        sermon.YouTubeVideoId = ExtractYouTubeId(sermon.VideoUrl);

                        // If no valid YouTube ID found, use a sample one
                        if (string.IsNullOrEmpty(sermon.YouTubeVideoId))
                        {
                            var random = new Random();
                            sermon.YouTubeVideoId = _sampleVideoIds[random.Next(_sampleVideoIds.Count)];
                        }

                        // Use high-quality thumbnail
                        sermon.ThumbnailUrl = GetRandomThumbnailUrl(sermon.YouTubeVideoId);
                    }

                    // Set default values if not provided
                    if (string.IsNullOrEmpty(sermon.Series))
                    {
                        sermon.Series = "Weekly Messages";
                    }

                    if (sermon.Date == default)
                    {
                        sermon.Date = DateTime.UtcNow;
                    }

                    var success = await _sermonService.CreateSermonAsync(sermon);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Divine message added successfully! ✨";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to add divine message. Please try again.";
                    }
                }
                return View(sermon);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding sermon: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while adding the divine message.";
                return View(sermon);
            }
        }

        // Edit sermon - GET
        [Authorize(Roles = "Admin,Pastor")]
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return NotFound();
                }

                var sermon = await _sermonService.GetSermonAsync(id);
                if (sermon == null)
                {
                    return NotFound();
                }
                return View(sermon);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading sermon for edit: {ex.Message}");
                TempData["ErrorMessage"] = "Error loading divine message for editing.";
                return RedirectToAction("Index");
            }
        }

        // Edit sermon - POST
        [HttpPost]
        [Authorize(Roles = "Admin,Pastor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Sermon sermon)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Update YouTube video ID
                    if (!string.IsNullOrEmpty(sermon.VideoUrl))
                    {
                        sermon.YouTubeVideoId = ExtractYouTubeId(sermon.VideoUrl);

                        // If no valid YouTube ID found, use a sample one
                        if (string.IsNullOrEmpty(sermon.YouTubeVideoId))
                        {
                            var random = new Random();
                            sermon.YouTubeVideoId = _sampleVideoIds[random.Next(_sampleVideoIds.Count)];
                        }

                        // Use high-quality thumbnail
                        sermon.ThumbnailUrl = GetRandomThumbnailUrl(sermon.YouTubeVideoId);
                    }

                    var success = await _sermonService.UpdateSermonAsync(sermon);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Divine message updated successfully! ✨";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to update divine message. Please try again.";
                    }
                }
                return View(sermon);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating sermon: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while updating the divine message.";
                return View(sermon);
            }
        }

        // Delete sermon
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["ErrorMessage"] = "Invalid divine message ID.";
                    return RedirectToAction("Index");
                }

                var success = await _sermonService.DeleteSermonAsync(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "Divine message deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete divine message.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting sermon: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while deleting the divine message.";
            }
            return RedirectToAction("Index");
        }

        // Download sermon audio
        public async Task<IActionResult> Download(string id)
        {
            try
            {
                var sermon = await _sermonService.GetSermonAsync(id);
                if (sermon == null)
                {
                    TempData["ErrorMessage"] = "Divine message not found.";
                    return RedirectToAction("Index");
                }

                // For demo purposes, provide a sample audio URL
                // In production, this would be your actual audio file URL
                var sampleAudioUrl = "https://www.soundjay.com/misc/sounds/bell-ringing-05.wav";

                TempData["SuccessMessage"] = "Divine message audio is being downloaded! 📥";
                return Redirect(sampleAudioUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading sermon: {ex.Message}");
                TempData["ErrorMessage"] = "Error downloading audio.";
                return RedirectToAction("Index");
            }
        }

        // Share sermon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShareSermon(string sermonId)
        {
            try
            {
                var sermon = await _sermonService.GetSermonAsync(sermonId);
                if (sermon != null)
                {
                    // In a real application, you would implement sharing logic
                    // For now, we'll just show a success message
                    TempData["SuccessMessage"] = $"Divine message '{sermon.Title}' shared successfully! 🔗";
                }
                else
                {
                    TempData["ErrorMessage"] = "Divine message not found for sharing.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sharing sermon: {ex.Message}");
                TempData["ErrorMessage"] = "Error sharing divine message.";
            }
            return RedirectToAction("Index");
        }

        // Play sermon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaySermon(string sermonId)
        {
            try
            {
                var sermon = await _sermonService.GetSermonAsync(sermonId);
                if (sermon != null)
                {
                    // Increment view count and redirect to watch page
                    await _sermonService.IncrementViewCountAsync(sermonId);
                    return RedirectToAction("Watch", new { id = sermonId });
                }
                else
                {
                    TempData["ErrorMessage"] = "Divine message not found.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error playing sermon: {ex.Message}");
                TempData["ErrorMessage"] = "Error playing divine message.";
            }
            return RedirectToAction("Index");
        }

        // Get sermons by series
        public async Task<IActionResult> Series(string seriesName)
        {
            try
            {
                var allSermons = await _sermonService.GetAllSermonsAsync();
                var seriesSermons = allSermons
                    .Where(s => s.Series == seriesName)
                    .OrderByDescending(s => s.Date)
                    .ToList();

                var viewModel = new SermonsViewModel
                {
                    Sermons = seriesSermons,
                    FeaturedSermon = seriesSermons.FirstOrDefault(),
                    SelectedFilter = "Series"
                };

                ViewBag.SeriesName = seriesName;
                return View("Index", viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading series: {ex.Message}");
                TempData["ErrorMessage"] = "Error loading divine message series.";
                return RedirectToAction("Index");
            }
        }

        // Helper method to create sample sermons for demo
        private async Task<List<Sermon>> CreateSampleSermonsAsync()
        {
            var sermons = new List<Sermon>();
            var random = new Random();

            for (int i = 0; i < 10; i++)
            {
                var sermon = new Sermon
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = _spiritualTopics[i],
                    Preacher = _preachers[i],
                    Description = GetSermonDescription(_spiritualTopics[i]),
                    Date = DateTime.UtcNow.AddDays(-random.Next(1, 90)),
                    Duration = GetRandomDuration(),
                    Series = _series[i],
                    YouTubeVideoId = _sampleVideoIds[i],
                    ThumbnailUrl = GetRandomThumbnailUrl(_sampleVideoIds[i]),
                    VideoUrl = $"https://www.youtube.com/watch?v={_sampleVideoIds[i]}",
                    ViewCount = GetRandomViewCount(),
                };

                await _sermonService.CreateSermonAsync(sermon);
                sermons.Add(sermon);
            }

            return sermons;
        }

        // Helper methods for realistic data
        private string GetSermonDescription(string title)
        {
            var descriptions = new Dictionary<string, string>
            {
                { "Sunday Morning Worship Service", "Join us for our complete Sunday worship service featuring powerful worship, communion, and an inspiring message about God's grace." },
                { "The Power of Faith", "Discover how faith can move mountains in your life and bring you closer to God's purpose. Learn practical steps to strengthen your faith in challenging times." },
                { "Overcoming Fear with God's Love", "Learn how to overcome fear and anxiety through the perfect love of God. This message will transform how you face life's challenges." },
                { "The Prodigal Son: A Story of Grace", "Dive deep into the parable of the Prodigal Son and discover the depth of God's unconditional love and forgiveness for all who return to Him." },
                { "Finding Peace in Turbulent Times", "In a world full of chaos and uncertainty, learn how to find the peace that surpasses all understanding through Christ Jesus." },
                { "The Armor of God", "Learn how to put on the full armor of God to stand against spiritual attacks and live victoriously in your Christian walk." },
                { "Walking in the Spirit", "Discover what it truly means to walk in the Spirit and how to be led by God in your daily decisions and relationships." },
                { "The Power of Prayer", "Unlock the transformative power of prayer in your life. Learn practical prayer principles that will deepen your relationship with God." },
                { "Christmas Eve Candlelight Service", "Celebrate the birth of our Savior in this special Christmas Eve service featuring carols, candlelight, and the Christmas story." },
                { "Living with Purpose", "Discover God's unique purpose for your life and learn how to live each day with eternal significance and divine direction." }
            };

            return descriptions.ContainsKey(title) ? descriptions[title] : "An inspiring message that will uplift your spirit and strengthen your faith journey.";
        }

        private string GetRandomDuration()
        {
            var durations = new[] { "45:30", "52:15", "38:20", "47:55", "55:10", "41:25", "49:40", "1:15:30", "1:28:45", "35:20" };
            var random = new Random();
            return durations[random.Next(durations.Length)];
        }

        private int GetRandomViewCount()
        {
            var random = new Random();
            return random.Next(1200, 4500);
        }

        // Helper method to get random thumbnail URL for variety
        private string GetRandomThumbnailUrl(string videoId)
        {
            var random = new Random();
            var thumbnailTypes = new List<string>
            {
                $"https://img.youtube.com/vi/{videoId}/maxresdefault.jpg",  // Highest quality
                $"https://img.youtube.com/vi/{videoId}/sddefault.jpg",      // Standard definition
                $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg",      // High quality
            };

            return thumbnailTypes[random.Next(thumbnailTypes.Count)];
        }

        // Helper method to extract YouTube video ID
        private string ExtractYouTubeId(string url)
        {
            try
            {
                var uri = new Uri(url);
                var query = HttpUtility.ParseQueryString(uri.Query);
                var videoId = query["v"] ?? string.Empty;

                if (!string.IsNullOrEmpty(videoId))
                {
                    return videoId;
                }

                // If URL parsing fails, try to extract ID from youtu.be format
                if (url.Contains("youtu.be/"))
                {
                    var parts = url.Split(new[] { "youtu.be/" }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 1)
                    {
                        return parts[1].Split('?')[0];
                    }
                }

                return string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        // Get current user ID
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }
}