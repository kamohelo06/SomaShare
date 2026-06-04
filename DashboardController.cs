using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SomaAfrika.Context;
using SomaAfrika.Models;
using SomaAfrika.Services;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly WishlistService _wishlistService;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, WishlistService wishlistService)
        {
            _context = context; _userManager = userManager; _wishlistService = wishlistService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _userManager.FindByIdAsync(userId!);
                var model = new DashboardViewModel
                {
                    MyListings = await _context.Textbooks.Where(x => x.UserId == userId).ToListAsync(),
                    MyOffers = await _context.Offers.Include(o => o.Textbook).Where(x => x.BuyerId == userId).ToListAsync(),
                    MyTransactions = await _context.Transactions.Include(t => t.Offer).ThenInclude(o => o.Textbook)
                        .Where(t => t.Offer.BuyerId == userId || t.Offer.Textbook.UserId == userId).ToListAsync(),
                    MyReviews = await _context.Reviews.Include(r => r.Reviewer)
                        .Where(r => r.ReviewedUserId == userId).OrderByDescending(r => r.CreatedAt).ToListAsync(),
                    MyWantedAds = await _context.WantedAds.Where(w => w.UserId == userId).ToListAsync(),
                    MyWishlist = await _wishlistService.GetUserWishlist(userId!),
                    TrustScore = user?.TrustScore ?? 0
                };
                return View(model);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error loading dashboard: {ex.Message}"; return View(new DashboardViewModel()); }
        }
    }
}
