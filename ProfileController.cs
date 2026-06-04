using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SomaAfrika.Models;

namespace SomaAfrika.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public ProfileController(UserManager<ApplicationUser> userManager) => _userManager = userManager;

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            return View(new ProfileViewModel { FullName = user.FullName, Campus = user.Campus, Email = user.Email ?? "", TrustScore = user.TrustScore });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return NotFound();
                user.FullName = model.FullName; user.Campus = model.Campus;
                await _userManager.UpdateAsync(user);
                TempData["SuccessMessage"] = "Iprofile ibuyekeziwe! (Profile updated!)";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = $"Error: {ex.Message}"; }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return NotFound();
                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (result.Succeeded) { TempData["SuccessMessage"] = "Password changed successfully!"; return RedirectToAction(nameof(Index)); }
                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            }
            catch (Exception ex) { ModelState.AddModelError("", $"Error: {ex.Message}"); }
            return View(model);
        }
    }
}
