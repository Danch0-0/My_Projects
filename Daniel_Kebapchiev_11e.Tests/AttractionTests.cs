using Daniel_Kebapchiev_11e.Controllers;
using Daniel_Kebapchiev_11e.Data;
using Daniel_Kebapchiev_11e.Data.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace Daniel_Kebapchiev_11e.Tests
{
    [TestFixture]
    public class AttractionTests
    {
        private AppDbContext _context = null!;
        private AttractionController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            // Seed base data
            var city = new City
            {
                Id = 1,
                Name = "София",
                Region = "Софийска",
                Description = "Столицата",
                Population = 1300000,
                ImageUrl = "https://example.com/sofia.jpg"
            };
            var category = new Category
            {
                Id = 1,
                Name = "Исторически",
                Description = "История",
                IconClass = "bi-bank",
                ColorCode = "#8B4513",
                IsNatural = false
            };
            _context.Cities.Add(city);
            _context.Categories.Add(category);

            var attraction = new Attraction
            {
                Id = 1,
                Name = "Боянска Църква",
                Description = "Средновековна църква с уникални фрески.",
                YearBuilt = 1259,
                EntryFee = 10,
                ImageUrl = "https://example.com/boyana.jpg",
                Address = "ул. Боянско езеро 1, София",
                CityId = 1,
                CategoryId = 1
            };
            _context.Attractions.Add(attraction);
            _context.SaveChanges();

            _controller = new AttractionController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        // ── READ ──────────────────────────────────────────────

        [Test]
        public void GetAll_ReturnsAllAttractions()
        {
            var result = _context.Attractions.ToList();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Боянска Църква"));
        }

        [Test]
        public void GetById_ValidId_ReturnsAttraction()
        {
            var result = _context.Attractions.Find(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.YearBuilt, Is.EqualTo(1259));
        }

        [Test]
        public void GetById_InvalidId_ReturnsNull()
        {
            var result = _context.Attractions.Find(999);

            Assert.That(result, Is.Null);
        }

        // ── CREATE ────────────────────────────────────────────

        [Test]
        public void Add_NewAttraction_AddsSuccessfully()
        {
            var newAttraction = new Attraction
            {
                Id = 2,
                Name = "Рилски Манастир",
                Description = "Най-известният православен манастир.",
                YearBuilt = 927,
                EntryFee = 0,
                ImageUrl = "https://example.com/rila.jpg",
                Address = "с. Рилски Манастир",
                CityId = 1,
                CategoryId = 1
            };

            _context.Attractions.Add(newAttraction);
            _context.SaveChanges();

            var added = _context.Attractions.FirstOrDefault(a => a.Name == "Рилски Манастир");
            Assert.That(added, Is.Not.Null);
            Assert.That(added!.YearBuilt, Is.EqualTo(927));
            Assert.That(added.EntryFee, Is.EqualTo(0));
        }

        // ── UPDATE ────────────────────────────────────────────

        [Test]
        public void Update_ExistingAttraction_UpdatesSuccessfully()
        {
            var attraction = _context.Attractions.Find(1)!;
            attraction.Name = "Боянска Църква (обновена)";
            attraction.EntryFee = 12;

            _context.Entry(attraction).State = EntityState.Modified;
            _context.SaveChanges();

            var updated = _context.Attractions.Find(1);
            Assert.That(updated!.Name, Is.EqualTo("Боянска Църква (обновена)"));
            Assert.That(updated.EntryFee, Is.EqualTo(12));
        }

        [Test]
        public void Update_NonExistingAttraction_DoesNotThrow()
        {
            var nonExisting = _context.Attractions.Find(999);
            Assert.That(nonExisting, Is.Null);
        }

        // ── DELETE ────────────────────────────────────────────

        [Test]
        public void Delete_ExistingAttraction_RemovesSuccessfully()
        {
            var attraction = _context.Attractions.Find(1);
            Assert.That(attraction, Is.Not.Null);

            _context.Attractions.Remove(attraction!);
            _context.SaveChanges();

            var deleted = _context.Attractions.Find(1);
            Assert.That(deleted, Is.Null);
        }

        [Test]
        public void Delete_NonExistingId_DoesNothing()
        {
            var countBefore = _context.Attractions.Count();
            var attraction = _context.Attractions.Find(999);

            if (attraction != null)
            {
                _context.Attractions.Remove(attraction);
                _context.SaveChanges();
            }

            var countAfter = _context.Attractions.Count();
            Assert.That(countAfter, Is.EqualTo(countBefore));
        }

        // ── VALIDATION ────────────────────────────────────────

        [Test]
        public void EntryFee_CanBeZero_ForFreeAttractions()
        {
            var freeAttraction = new Attraction
            {
                Id = 3,
                Name = "Витоша",
                Description = "Природен парк.",
                YearBuilt = 1934,
                EntryFee = 0,
                ImageUrl = "https://example.com/vitosha.jpg",
                Address = "Витоша, София",
                CityId = 1,
                CategoryId = 1
            };

            _context.Attractions.Add(freeAttraction);
            _context.SaveChanges();

            var result = _context.Attractions.Find(3);
            Assert.That(result!.EntryFee, Is.EqualTo(0));
        }

        [Test]
        public void Attraction_HasCorrectCity()
        {
            var attraction = _context.Attractions
                .Include(a => a.City)
                .FirstOrDefault(a => a.Id == 1);

            Assert.That(attraction, Is.Not.Null);
            Assert.That(attraction!.City.Name, Is.EqualTo("София"));
        }
    }
}
