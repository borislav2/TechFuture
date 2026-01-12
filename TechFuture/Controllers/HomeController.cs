using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechFuture.Data;

namespace TechFuture.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Вземаме последните 3 статии за началната страница
            var latestArticles = await _context.Articles
                .OrderByDescending(a => a.Id)
                .Take(3)
                .ToListAsync();

            return View(latestArticles);
        }
    }
}