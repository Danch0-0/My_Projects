using Daniel_Kebapchiev_11e.Data;
using Daniel_Kebapchiev_11e.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Daniel_Kebapchiev_11e.Controllers
{
    public class AttractionController : Controller
    {
        private readonly AppDbContext _context;

        public AttractionController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Attraction
        public IActionResult Index()
        {
            var attractions = _context.Attractions
                .Include(a => a.City)
                .Include(a => a.Category)
                .Include(a => a.Reviews)
                .ToList();
            return View(attractions);
        }

        // GET: Attraction/Details/5
        public IActionResult Details(int id)
        {
            var attraction = _context.Attractions
                .Include(a => a.City)
                .Include(a => a.Category)
                .Include(a => a.Reviews)
                .Include(a => a.Photos)
                .FirstOrDefault(a => a.Id == id);

            if (attraction == null) return NotFound();
            return View(attraction);
        }

        // GET: Attraction/Create
        public IActionResult Create()
        {
            ViewBag.Cities = new SelectList(_context.Cities, "Id", "Name");
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Attraction/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Attraction attraction)
        {
            if (ModelState.IsValid)
            {
                _context.Attractions.Add(attraction);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Cities = new SelectList(_context.Cities, "Id", "Name", attraction.CityId);
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", attraction.CategoryId);
            return View(attraction);
        }

        // GET: Attraction/Edit/5
        public IActionResult Edit(int id)
        {
            var attraction = _context.Attractions.Find(id);
            if (attraction == null) return NotFound();

            ViewBag.Cities = new SelectList(_context.Cities, "Id", "Name", attraction.CityId);
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", attraction.CategoryId);
            return View(attraction);
        }

        // POST: Attraction/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Attraction attraction)
        {
            if (id != attraction.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Entry(attraction).State = EntityState.Modified;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Cities = new SelectList(_context.Cities, "Id", "Name", attraction.CityId);
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", attraction.CategoryId);
            return View(attraction);
        }

        // GET: Attraction/Delete/5
        public IActionResult Delete(int id)
        {
            var attraction = _context.Attractions
                .Include(a => a.City)
                .Include(a => a.Category)
                .FirstOrDefault(a => a.Id == id);

            if (attraction == null) return NotFound();
            return View(attraction);
        }

        // POST: Attraction/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var attraction = _context.Attractions.Find(id);
            if (attraction != null)
            {
                _context.Attractions.Remove(attraction);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
