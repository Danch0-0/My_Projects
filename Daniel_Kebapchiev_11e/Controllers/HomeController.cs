using Daniel_Kebapchiev_11e.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Daniel_Kebapchiev_11e.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var topAttractions = _context.Attractions
                .Include(a => a.City)
                .Include(a => a.Category)
                .Include(a => a.Reviews)
                .OrderByDescending(a => a.Reviews.Any() ? a.Reviews.Average(r => r.Rating) : 0)
                .Take(6)
                .ToList();

            ViewBag.TotalAttractions = _context.Attractions.Count();
            ViewBag.TotalCities = _context.Cities.Count();
            ViewBag.TotalCategories = _context.Categories.Count();

            return View(topAttractions);
        }
    }
}
