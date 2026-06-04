using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SomaAfrika.Services;

namespace SomaAfrika.Controllers
{
    /// <summary>Innovation feature: Wishlist/Favourites system for buyers.</summary>
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly WishlistService _wishlistService;
        public WishlistController(WishlistService wishlistService) => _wishlistService = wishlistService;

        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var items = await _wishlistService.GetUserWishlist(userId);
                return View(items);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return View(new List<SomaAfrika.Models.Wishlist>()); }
        }

        public async Task<IActionResult> Add(int textbookId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var added = await _wishlistService.AddToWishlist(userId, textbookId);
                TempData[added ? "SuccessMessage" : "ErrorMessage"] = added ? "Added to your wishlist! ❤️" : "Already in your wishlist.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction("Details", "Textbooks", new { id = textbookId });
        }

        public async Task<IActionResult> Remove(int textbookId, string? returnUrl)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                await _wishlistService.RemoveFromWishlist(userId, textbookId);
                TempData["SuccessMessage"] = "Removed from wishlist.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return returnUrl != null ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
        }
    }
}
