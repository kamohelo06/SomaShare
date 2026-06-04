using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SomaAfrika.Models;
using SomaAfrika.Services;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class TextbooksController : Controller
    {
        private readonly TextbookService _textbookService;
        public TextbooksController(TextbookService textbookService) => _textbookService = textbookService;

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search, string? condition,
            string? campus, decimal? minPrice, decimal? maxPrice, string? sortBy, int page = 1)
        {
            try
            {
                var model = await _textbookService.GetFilteredTextbooks(search, condition, campus, minPrice, maxPrice, sortBy, page);
                return View(model);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return View(new TextbookFilterViewModel()); }
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var textbook = await _textbookService.GetById(id);
                if (textbook == null) return NotFound();
                return View(textbook);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return RedirectToAction(nameof(Index)); }
        }

        [Authorize(Roles = "Seller,Admin")]
        public IActionResult Create() => View(new Textbook());

        [HttpPost][ValidateAntiForgeryToken][Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Create(Textbook model, IFormFile? imageFile)
        {
            ModelState.Remove("UserId"); ModelState.Remove("User");
            ModelState.Remove("Offers"); ModelState.Remove("TextbookTags"); ModelState.Remove("Wishlists");
            if (!ModelState.IsValid) return View(model);
            try
            {
                model.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                await _textbookService.Create(model, imageFile);
                TempData["SuccessMessage"] = "Isincwadi sakhiwe ngempumelelo! (Textbook listed successfully!)";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { ModelState.AddModelError("", $"Failed: {ex.Message}"); return View(model); }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var textbook = await _textbookService.GetById(id);
                if (textbook == null) return NotFound();
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (textbook.UserId != userId && !User.IsInRole("Admin")) return Forbid();
                return View(textbook);
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; return RedirectToAction(nameof(Index)); }
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Textbook model, IFormFile? imageFile)
        {
            ModelState.Remove("UserId"); ModelState.Remove("User");
            ModelState.Remove("Offers"); ModelState.Remove("TextbookTags"); ModelState.Remove("Wishlists");
            if (!ModelState.IsValid) return View(model);
            try
            {
                var existing = await _textbookService.GetById(id);
                if (existing == null) return NotFound();
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (existing.UserId != userId && !User.IsInRole("Admin")) return Forbid();
                existing.Title = model.Title; existing.Author = model.Author;
                existing.ISBN = model.ISBN; existing.CourseCode = model.CourseCode;
                existing.Condition = model.Condition; existing.Price = model.Price; existing.Campus = model.Campus;
                await _textbookService.Update(existing, imageFile);
                TempData["SuccessMessage"] = "Textbook updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { ModelState.AddModelError("", $"Failed: {ex.Message}"); return View(model); }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var textbook = await _textbookService.GetById(id);
                if (textbook == null) return NotFound();
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (textbook.UserId != userId && !User.IsInRole("Admin")) return Forbid();
                await _textbookService.Delete(id);
                TempData["SuccessMessage"] = "Textbook deleted.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction(nameof(Index));
        }
    }
}
