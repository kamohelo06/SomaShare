using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SomaAfrika.Context;
using SomaAfrika.Services;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ReviewService _reviewService;

        public TransactionsController(ApplicationDbContext context, ReviewService reviewService)
        {
            _context = context; _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var data = await _context.Transactions.Include(t => t.Offer).ThenInclude(o => o.Textbook)
                    .Include(t => t.Offer.Buyer)
                    .Where(t => t.Offer.BuyerId == userId || t.Offer.Textbook.UserId == userId)
                    .OrderByDescending(t => t.CreatedAt).ToListAsync();
                return View(data);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return View(new List<SomaAfrika.Models.Transaction>()); }
        }

        [Authorize]
        public async Task<IActionResult> Complete(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var t = await _context.Transactions.Include(tr => tr.Offer).FirstOrDefaultAsync(tr => tr.Id == id);
                if (t == null) return NotFound();
                if (t.Offer.BuyerId != userId && t.Offer.Textbook?.UserId != userId) return Forbid();
                t.IsCompleted = true;
                await _context.SaveChangesAsync();
                await _reviewService.UpdateTrustScore(t.Offer.BuyerId);
                TempData["SuccessMessage"] = "Transaction marked as complete! Siyabonga ngokusebenzisa SomaAfrika.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
