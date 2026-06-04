using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaAfrika.Context;
using SomaAfrika.Models;

namespace SomaAfrika.Controllers
{
    /// <summary>Admin dashboard for managing users, listings, and platform data.</summary>
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context; _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.TotalUsers = await _userManager.Users.CountAsync();
                ViewBag.TotalTextbooks = await _context.Textbooks.CountAsync();
                ViewBag.TotalOffers = await _context.Offers.CountAsync();
                ViewBag.TotalTransactions = await _context.Transactions.CountAsync();
                ViewBag.CompletedTransactions = await _context.Transactions.CountAsync(t => t.IsCompleted);
                ViewBag.TotalWantedAds = await _context.WantedAds.CountAsync();
                var recentListings = await _context.Textbooks.Include(t => t.User)
                    .OrderByDescending(t => t.Id).Take(10).ToListAsync();
                return View(recentListings);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return View(new List<Textbook>()); }
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> DeleteListing(int id)
        {
            try
            {
                var t = await _context.Textbooks.FindAsync(id);
                if (t != null) { _context.Textbooks.Remove(t); await _context.SaveChangesAsync(); TempData["SuccessMessage"] = "Listing deleted."; }
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction(nameof(Index));
        }
    }
}
