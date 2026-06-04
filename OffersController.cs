using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SomaAfrika.Services;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class OffersController : Controller
    {
        private readonly OfferService _offerService;
        public OffersController(OfferService offerService) => _offerService = offerService;

        [HttpPost][ValidateAntiForgeryToken][Authorize(Roles = "Buyer,Admin")]
        public async Task<IActionResult> Create(int textbookId, decimal amount)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var success = await _offerService.CreateOffer(textbookId, amount, userId);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success ? "Offer submitted! Umnikazi uzokwaziswa. (The owner will be notified.)" : "You cannot make an offer on your own textbook.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction("Details", "Textbooks", new { id = textbookId });
        }

        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Accept(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var success = await _offerService.AcceptOffer(id, userId);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success ? "Offer accepted! Transaction created." : "Cannot accept this offer.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction("Index", "Dashboard");
        }

        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var success = await _offerService.RejectOffer(id, userId);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] = success ? "Offer rejected." : "Cannot reject this offer.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
