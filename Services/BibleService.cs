using FaithConnect.Web.Models;

namespace FaithConnect.Web.Services
{
    public interface IBibleService
    {
        Task<BibleVerse?> GetDailyVerseAsync();
        Task<List<ReadingPlan>> GetReadingPlansAsync();
        Task<List<BibleVerse>> GetBookmarksAsync(string userId);
        Task<bool> BookmarkVerseAsync(string userId, string verseId);
        Task<bool> StartReadingPlanAsync(string userId, string planId);
        Task<List<BibleVerse>> GetVersesByTopicAsync(string topic);
    }

    public class BibleService : IBibleService
    {
        private readonly IFirebaseService _firebaseService;
        private readonly Random _random = new Random();

        public BibleService(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        public async Task<BibleVerse?> GetDailyVerseAsync()
        {
            // Rotate through different inspirational verses
            var dailyVerses = GetDailyVerses();
            var today = DateTime.UtcNow.DayOfYear % dailyVerses.Count;
            return dailyVerses[today];
        }

        public async Task<List<ReadingPlan>> GetReadingPlansAsync()
        {
            var plans = await _firebaseService.GetListAsync<ReadingPlan>("bible_reading_plans");

            if (!plans.Any())
            {
                // Create demo plans if none exist
                plans = CreateDemoPlans();
            }

            return plans;
        }

        public async Task<List<BibleVerse>> GetBookmarksAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return new List<BibleVerse>();

            return await _firebaseService.GetListAsync<BibleVerse>($"users/{userId}/bookmarks");
        }

        public async Task<bool> BookmarkVerseAsync(string userId, string verseId)
        {
            try
            {
                var verse = await GetDailyVerseAsync();
                if (verse != null)
                {
                    verse.Id = Guid.NewGuid().ToString();
                    await _firebaseService.PushAsync($"users/{userId}/bookmarks", verse);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> StartReadingPlanAsync(string userId, string planId)
        {
            try
            {
                // Implementation for starting a reading plan
                // This would update user's reading progress
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<BibleVerse>> GetVersesByTopicAsync(string topic)
        {
            var allVerses = GetDailyVerses();
            return allVerses.Where(v => v.Topics?.Any(t =>
                t.ToLower().Contains(topic.ToLower())) == true).ToList();
        }

        private List<BibleVerse> GetDailyVerses()
        {
            return new List<BibleVerse>
            {
                new BibleVerse
                {
                    Id = "1",
                    Book = "John",
                    Chapter = 3,
                    Verse = 16,
                    Text = "For God so loved the world that he gave his one and only Son, that whoever believes in him shall not perish but have eternal life.",
                    Reference = "John 3:16",
                    Topics = new List<string> { "Love", "Salvation", "Eternal Life" }
                },
                new BibleVerse
                {
                    Id = "2",
                    Book = "Philippians",
                    Chapter = 4,
                    Verse = 13,
                    Text = "I can do all this through him who gives me strength.",
                    Reference = "Philippians 4:13",
                    Topics = new List<string> { "Strength", "Faith", "Empowerment" }
                },
                new BibleVerse
                {
                    Id = "3",
                    Book = "Jeremiah",
                    Chapter = 29,
                    Verse = 11,
                    Text = "For I know the plans I have for you, declares the Lord, plans to prosper you and not to harm you, plans to give you hope and a future.",
                    Reference = "Jeremiah 29:11",
                    Topics = new List<string> { "Hope", "Future", "God's Plan" }
                },
                new BibleVerse
                {
                    Id = "4",
                    Book = "Psalm",
                    Chapter = 23,
                    Verse = 1,
                    Text = "The Lord is my shepherd, I lack nothing.",
                    Reference = "Psalm 23:1",
                    Topics = new List<string> { "Provision", "Guidance", "Peace" }
                },
                new BibleVerse
                {
                    Id = "5",
                    Book = "Romans",
                    Chapter = 8,
                    Verse = 28,
                    Text = "And we know that in all things God works for the good of those who love him, who have been called according to his purpose.",
                    Reference = "Romans 8:28",
                    Topics = new List<string> { "Purpose", "God's Will", "Trust" }
                },
                new BibleVerse
                {
                    Id = "6",
                    Book = "Isaiah",
                    Chapter = 41,
                    Verse = 10,
                    Text = "So do not fear, for I am with you; do not be dismayed, for I am your God. I will strengthen you and help you; I will uphold you with my righteous right hand.",
                    Reference = "Isaiah 41:10",
                    Topics = new List<string> { "Courage", "Strength", "Fear" }
                },
                new BibleVerse
                {
                    Id = "7",
                    Book = "Matthew",
                    Chapter = 11,
                    Verse = 28,
                    Text = "Come to me, all you who are weary and burdened, and I will give you rest.",
                    Reference = "Matthew 11:28",
                    Topics = new List<string> { "Rest", "Peace", "Comfort" }
                },
                new BibleVerse
                {
                    Id = "8",
                    Book = "Proverbs",
                    Chapter = 3,
                    Verse = 5,
                    Text = "Trust in the Lord with all your heart and lean not on your own understanding.",
                    Reference = "Proverbs 3:5",
                    Topics = new List<string> { "Trust", "Wisdom", "Faith" }
                },
                new BibleVerse
                {
                    Id = "9",
                    Book = "2 Timothy",
                    Chapter = 1,
                    Verse = 7,
                    Text = "For the Spirit God gave us does not make us timid, but gives us power, love and self-discipline.",
                    Reference = "2 Timothy 1:7",
                    Topics = new List<string> { "Courage", "Power", "Holy Spirit" }
                },
                new BibleVerse
                {
                    Id = "10",
                    Book = "Psalm",
                    Chapter = 46,
                    Verse = 1,
                    Text = "God is our refuge and strength, an ever-present help in trouble.",
                    Reference = "Psalm 46:1",
                    Topics = new List<string> { "Refuge", "Strength", "Help" }
                },
                new BibleVerse
                {
                    Id = "11",
                    Book = "1 Corinthians",
                    Chapter = 16,
                    Verse = 13,
                    Text = "Be on your guard; stand firm in the faith; be courageous; be strong.",
                    Reference = "1 Corinthians 16:13",
                    Topics = new List<string> { "Faith", "Courage", "Strength" }
                },
                new BibleVerse
                {
                    Id = "12",
                    Book = "Joshua",
                    Chapter = 1,
                    Verse = 9,
                    Text = "Have I not commanded you? Be strong and courageous. Do not be afraid; do not be discouraged, for the Lord your God will be with you wherever you go.",
                    Reference = "Joshua 1:9",
                    Topics = new List<string> { "Courage", "Strength", "God's Presence" }
                },
                new BibleVerse
                {
                    Id = "13",
                    Book = "Psalm",
                    Chapter = 121,
                    Verse = 1,
                    Text = "I lift up my eyes to the mountains—where does my help come from? My help comes from the Lord, the Maker of heaven and earth.",
                    Reference = "Psalm 121:1-2",
                    Topics = new List<string> { "Help", "Trust", "Creation" }
                },
                new BibleVerse
                {
                    Id = "14",
                    Book = "Romans",
                    Chapter = 15,
                    Verse = 13,
                    Text = "May the God of hope fill you with all joy and peace as you trust in him, so that you may overflow with hope by the power of the Holy Spirit.",
                    Reference = "Romans 15:13",
                    Topics = new List<string> { "Hope", "Joy", "Peace" }
                },
                new BibleVerse
                {
                    Id = "15",
                    Book = "1 Peter",
                    Chapter = 5,
                    Verse = 7,
                    Text = "Cast all your anxiety on him because he cares for you.",
                    Reference = "1 Peter 5:7",
                    Topics = new List<string> { "Anxiety", "Care", "Trust" }
                },
                new BibleVerse
                {
                    Id = "16",
                    Book = "Ephesians",
                    Chapter = 2,
                    Verse = 8,
                    Text = "For it is by grace you have been saved, through faith—and this is not from yourselves, it is the gift of God.",
                    Reference = "Ephesians 2:8",
                    Topics = new List<string> { "Grace", "Salvation", "Faith" }
                },
                new BibleVerse
                {
                    Id = "17",
                    Book = "Psalm",
                    Chapter = 139,
                    Verse = 14,
                    Text = "I praise you because I am fearfully and wonderfully made; your works are wonderful, I know that full well.",
                    Reference = "Psalm 139:14",
                    Topics = new List<string> { "Identity", "Creation", "Praise" }
                },
                new BibleVerse
                {
                    Id = "18",
                    Book = "Colossians",
                    Chapter = 3,
                    Verse = 23,
                    Text = "Whatever you do, work at it with all your heart, as working for the Lord, not for human masters.",
                    Reference = "Colossians 3:23",
                    Topics = new List<string> { "Work", "Excellence", "Dedication" }
                },
                new BibleVerse
                {
                    Id = "19",
                    Book = "Galatians",
                    Chapter = 5,
                    Verse = 22,
                    Text = "But the fruit of the Spirit is love, joy, peace, forbearance, kindness, goodness, faithfulness.",
                    Reference = "Galatians 5:22",
                    Topics = new List<string> { "Fruit of Spirit", "Character", "Holy Spirit" }
                },
                new BibleVerse
                {
                    Id = "20",
                    Book = "Matthew",
                    Chapter = 6,
                    Verse = 33,
                    Text = "But seek first his kingdom and his righteousness, and all these things will be given to you as well.",
                    Reference = "Matthew 6:33",
                    Topics = new List<string> { "Priorities", "Kingdom", "Provision" }
                },
                new BibleVerse
                {
                    Id = "21",
                    Book = "Hebrews",
                    Chapter = 11,
                    Verse = 1,
                    Text = "Now faith is confidence in what we hope for and assurance about what we do not see.",
                    Reference = "Hebrews 11:1",
                    Topics = new List<string> { "Faith", "Hope", "Assurance" }
                },
                new BibleVerse
                {
                    Id = "22",
                    Book = "Psalm",
                    Chapter = 34,
                    Verse = 8,
                    Text = "Taste and see that the Lord is good; blessed is the one who takes refuge in him.",
                    Reference = "Psalm 34:8",
                    Topics = new List<string> { "Goodness", "Refuge", "Blessing" }
                },
                new BibleVerse
                {
                    Id = "23",
                    Book = "James",
                    Chapter = 1,
                    Verse = 5,
                    Text = "If any of you lacks wisdom, you should ask God, who gives generously to all without finding fault, and it will be given to you.",
                    Reference = "James 1:5",
                    Topics = new List<string> { "Wisdom", "Prayer", "Guidance" }
                },
                new BibleVerse
                {
                    Id = "24",
                    Book = "Micah",
                    Chapter = 6,
                    Verse = 8,
                    Text = "He has shown you, O mortal, what is good. And what does the Lord require of you? To act justly and to love mercy and to walk humbly with your God.",
                    Reference = "Micah 6:8",
                    Topics = new List<string> { "Justice", "Mercy", "Humility" }
                },
                new BibleVerse
                {
                    Id = "25",
                    Book = "1 John",
                    Chapter = 4,
                    Verse = 18,
                    Text = "There is no fear in love. But perfect love drives out fear, because fear has to do with punishment. The one who fears is not made perfect in love.",
                    Reference = "1 John 4:18",
                    Topics = new List<string> { "Love", "Fear", "Perfect Love" }
                },
                new BibleVerse
                {
                    Id = "26",
                    Book = "Psalm",
                    Chapter = 37,
                    Verse = 4,
                    Text = "Take delight in the Lord, and he will give you the desires of your heart.",
                    Reference = "Psalm 37:4",
                    Topics = new List<string> { "Delight", "Desires", "Heart" }
                },
                new BibleVerse
                {
                    Id = "27",
                    Book = "Isaiah",
                    Chapter = 40,
                    Verse = 31,
                    Text = "But those who hope in the Lord will renew their strength. They will soar on wings like eagles; they will run and not grow weary, they will walk and not be faint.",
                    Reference = "Isaiah 40:31",
                    Topics = new List<string> { "Hope", "Strength", "Renewal" }
                },
                new BibleVerse
                {
                    Id = "28",
                    Book = "Romans",
                    Chapter = 12,
                    Verse = 2,
                    Text = "Do not conform to the pattern of this world, but be transformed by the renewing of your mind. Then you will be able to test and approve what God's will is—his good, pleasing and perfect will.",
                    Reference = "Romans 12:2",
                    Topics = new List<string> { "Transformation", "Renewal", "God's Will" }
                },
                new BibleVerse
                {
                    Id = "29",
                    Book = "2 Corinthians",
                    Chapter = 5,
                    Verse = 17,
                    Text = "Therefore, if anyone is in Christ, the new creation has come: The old has gone, the new is here!",
                    Reference = "2 Corinthians 5:17",
                    Topics = new List<string> { "New Creation", "Transformation", "Salvation" }
                },
                new BibleVerse
                {
                    Id = "30",
                    Book = "Psalm",
                    Chapter = 91,
                    Verse = 1,
                    Text = "Whoever dwells in the shelter of the Most High will rest in the shadow of the Almighty.",
                    Reference = "Psalm 91:1",
                    Topics = new List<string> { "Protection", "Rest", "Shelter" }
                }
            };
        }

        private List<ReadingPlan> CreateDemoPlans()
        {
            return new List<ReadingPlan>
            {
                new ReadingPlan
                {
                    Id = "1",
                    Title = "30 Days with Jesus ✝️",
                    Description = "Walk through the Gospels and discover Jesus' teachings and miracles",
                    Duration = 30,
                    Progress = 0,
                    Verses = new List<string> { "John 1:1-5", "Matthew 5:1-12", "Luke 15:1-7", "Mark 4:35-41" },
                    StartDate = DateTime.UtcNow,
                    Category = "Gospels"
                },
                new ReadingPlan
                {
                    Id = "2",
                    Title = "Psalms of Comfort 🕊️",
                    Description = "Find peace and comfort in the Psalms during difficult times",
                    Duration = 7,
                    Progress = 25,
                    Verses = new List<string> { "Psalm 23", "Psalm 91", "Psalm 121", "Psalm 46" },
                    StartDate = DateTime.UtcNow.AddDays(-2),
                    Category = "Psalms"
                },
                new ReadingPlan
                {
                    Id = "3",
                    Title = "Proverbs Wisdom 📚",
                    Description = "Daily wisdom from the book of Proverbs for practical living",
                    Duration = 31,
                    Progress = 65,
                    Verses = new List<string> { "Proverbs 1:1-7", "Proverbs 3:5-6", "Proverbs 16:3", "Proverbs 31:10-31" },
                    StartDate = DateTime.UtcNow.AddDays(-20),
                    Category = "Wisdom"
                },
                new ReadingPlan
                {
                    Id = "4",
                    Title = "Romans Faith Journey 🙏",
                    Description = "Deep dive into Paul's letter to the Romans about faith and grace",
                    Duration = 21,
                    Progress = 10,
                    Verses = new List<string> { "Romans 1:16-17", "Romans 8:1-2", "Romans 12:1-2", "Romans 15:13" },
                    StartDate = DateTime.UtcNow.AddDays(-5),
                    Category = "Epistles"
                },
                new ReadingPlan
                {
                    Id = "5",
                    Title = "Isaiah Prophecies 🔮",
                    Description = "Explore the prophecies of Isaiah about the Messiah",
                    Duration = 14,
                    Progress = 0,
                    Verses = new List<string> { "Isaiah 7:14", "Isaiah 9:6-7", "Isaiah 53", "Isaiah 61:1-3" },
                    StartDate = DateTime.UtcNow,
                    Category = "Prophecy"
                }
            };
        }
    }
}