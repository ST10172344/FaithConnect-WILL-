using Microsoft.AspNetCore.Mvc;
using FaithConnect.Web.Services;
using FaithConnect.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FaithConnect.Web.Controllers
{
    [Authorize]
    public class CommunityController : Controller
    {
        private readonly ICommunityService _communityService;
        private readonly IAuthService _authService;

        public CommunityController(ICommunityService communityService, IAuthService authService)
        {
            _communityService = communityService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new CommunityViewModel
            {
                Posts = await _communityService.GetPostsAsync(),
                CurrentUser = await _authService.GetCurrentUserAsync(User)
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(CreatePostModel model)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = new CommunityViewModel
                {
                    Posts = await _communityService.GetPostsAsync(),
                    CurrentUser = await _authService.GetCurrentUserAsync(User),
                    NewPost = model
                };
                return View("Index", viewModel);
            }

            var userId = GetCurrentUserId();
            var userName = User.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

            var success = await _communityService.CreatePostAsync(userId, userName, model.Content, model.Type);

            if (success)
            {
                TempData["SuccessMessage"] = "Post created successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create post.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> LikePost(string postId)
        {
            var userId = GetCurrentUserId();
            var success = await _communityService.LikePostAsync(postId, userId);

            if (success)
            {
                TempData["SuccessMessage"] = "Post liked!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SharePost(string postId)
        {
            // Implementation for sharing post
            TempData["SuccessMessage"] = "Post shared!";
            return RedirectToAction("Index");
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }
    }
}