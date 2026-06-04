using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomaAfrika.Context;

namespace SomaAfrika.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            try
            {
                var recent = await _context.Textbooks.Include(t => t.User)
                    .OrderByDescending(t => t.Id).Take(6).ToListAsync();
                return View(recent);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading page: {ex.Message}";
                return View(new List<SomaAfrika.Models.Textbook>());
            }
        }
        public IActionResult Privacy() => View();
    }
}
