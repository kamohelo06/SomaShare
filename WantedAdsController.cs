using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SomaAfrika.Context;
using SomaAfrika.Models;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class WantedAdsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public WantedAdsController(ApplicationDbContext context) => _context = context;

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search)
        {
            try
            {
                var query = _context.WantedAds.Include(w => w.User).Where(w => w.IsActive).AsQueryable();
                if (!string.IsNullOrEmpty(search))
                    query = query.Where(w => w.Title.Contains(search) || w.Author.Contains(search) || w.ISBN.Contains(search) || w.Course.Contains(search));
                return View(await query.OrderByDescending(w => w.CreatedAt).ToListAsync());
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return View(new List<WantedAd>()); }
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var ad = await _context.WantedAds.Include(w => w.User).FirstOrDefaultAsync(w => w.Id == id);
            return ad == null ? NotFound() : View(ad);
        }

        [Authorize(Roles = "Buyer,Admin")]
        public IActionResult Create() => View();

        [HttpPost][ValidateAntiForgeryToken][Authorize(Roles = "Buyer,Admin")]
        public async Task<IActionResult> Create(WantedAd model)
        {
            ModelState.Remove("UserId"); ModelState.Remove("User"); ModelState.Remove("Offers");
            if (!ModelState.IsValid) return View(model);
            try
            {
                model.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                _context.WantedAds.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Wanted ad posted! Siyathemba uzothola isincwadi sakho. (We hope you find your book.)";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { ModelState.AddModelError("", $"Failed: {ex.Message}"); return View(model); }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ad = await _context.WantedAds.FindAsync(id);
            if (ad == null) return NotFound();
            if (ad.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
            return View(ad);
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WantedAd model)
        {
            ModelState.Remove("UserId"); ModelState.Remove("User"); ModelState.Remove("Offers");
            if (!ModelState.IsValid) return View(model);
            try
            {
                var existing = await _context.WantedAds.FindAsync(id);
                if (existing == null) return NotFound();
                if (existing.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
                existing.Title = model.Title; existing.Description = model.Description;
                existing.Author = model.Author; existing.ISBN = model.ISBN;
                existing.Course = model.Course; existing.MaxPrice = model.MaxPrice; existing.Campus = model.Campus;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Wanted ad updated!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { ModelState.AddModelError("", $"Failed: {ex.Message}"); return View(model); }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var ad = await _context.WantedAds.FindAsync(id);
                if (ad == null) return NotFound();
                if (ad.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier) && !User.IsInRole("Admin")) return Forbid();
                _context.WantedAds.Remove(ad);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Wanted ad deleted.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction(nameof(Index));
        }
    }
}
