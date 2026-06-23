using Daniel_Kebapchiev_11e.Data;
using Daniel_Kebapchiev_11e.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Daniel_Kebapchiev_11e.Controllers
{
    public class CityController : Controller
    {
        private readonly AppDbContext _context;

        public CityController(AppDbContext context)
        {
            _context = context;
        }

        // GET: City
        public IActionResult Index()
        {
            var cities = _context.Cities
                .Include(c => c.Attractions)
                .ToList();
            return View(cities);
        }

        // GET: City/Details/5
        public IActionResult Details(int id)
        {
            var city = _context.Cities
                .Include(c => c.Attractions)
                    .ThenInclude(a => a.Category)
                .FirstOrDefault(c => c.Id == id);

            if (city == null) return NotFound();
            return View(city);
        }

        // GET: City/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: City/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(City city)
        {
            if (ModelState.IsValid)
            {
                _context.Cities.Add(city);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(city);
        }

        // GET: City/Edit/5
        public IActionResult Edit(int id)
        {
            var city = _context.Cities.Find(id);
            if (city == null) return NotFound();
            return View(city);
        }

        // POST: City/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, City city)
        {
            if (id != city.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Entry(city).State = EntityState.Modified;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(city);
        }

        // GET: City/Delete/5
        public IActionResult Delete(int id)
        {
            var city = _context.Cities
                .Include(c => c.Attractions)
                .FirstOrDefault(c => c.Id == id);

            if (city == null) return NotFound();
            return View(city);
        }

        // POST: City/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var city = _context.Cities.Find(id);
            if (city != null)
            {
                _context.Cities.Remove(city);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
