namespace FaithConnect.Web.Models.ViewModels
{
    public class CommunityViewModel
    {
        public List<CommunityPost> Posts { get; set; } = new List<CommunityPost>();
        public User? CurrentUser { get; set; }
        public CreatePostModel NewPost { get; set; } = new CreatePostModel();
    }

    public class CreatePostModel
    {
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = "testimony";
    }
}