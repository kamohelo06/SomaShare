using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SomaAfrika.Services;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ReviewService _reviewService;
        public ReviewsController(ReviewService reviewService) => _reviewService = reviewService;

        public IActionResult Create(string userId) { ViewBag.ReviewedUserId = userId; return View(); }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string reviewedUserId, int rating, string comment)
        {
            try
            {
                var reviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var success = await _reviewService.CreateReview(reviewerId, reviewedUserId, rating, comment ?? "");
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success ? "Ngiyabonga! Review submitted successfully." : "You cannot review yourself.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction("Index", "Dashboard");
        }

        [AllowAnonymous]
        public async Task<IActionResult> UserReviews(string id)
        {
            var reviews = await _reviewService.GetReviewsForUser(id);
            ViewBag.ReviewedUserId = id;
            return View(reviews);
        }
    }
}
