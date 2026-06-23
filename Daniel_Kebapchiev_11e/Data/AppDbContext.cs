using Daniel_Kebapchiev_11e.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Daniel_Kebapchiev_11e.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Attraction> Attractions { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Photo> Photos { get; set; }

        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(Configuration.ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Исторически", Description = "Исторически паметници и обекти", IconClass = "bi-bank", ColorCode = "#8B4513", IsNatural = false },
                new Category { Id = 2, Name = "Природни", Description = "Природни забележителности и паркове", IconClass = "bi-tree", ColorCode = "#228B22", IsNatural = true },
                new Category { Id = 3, Name = "Религиозни", Description = "Църкви, манастири и свети места", IconClass = "bi-brightness-high", ColorCode = "#DAA520", IsNatural = false },
                new Category { Id = 4, Name = "Музеи", Description = "Музеи и галерии", IconClass = "bi-easel", ColorCode = "#4169E1", IsNatural = false },
                new Category { Id = 5, Name = "Археологически", Description = "Археологически обекти и разкопки", IconClass = "bi-gem", ColorCode = "#8B008B", IsNatural = false }
            );

            modelBuilder.Entity<City>().HasData(
                new City { Id = 1, Name = "София", Region = "Софийска област", Description = "Столицата на България, един от най-старите градове в Европа.", Population = 1307439, ImageUrl = "/images/sofia.jpg" },
                new City { Id = 2, Name = "Пловдив", Region = "Пловдивска област", Description = "Вторият по големина град в България, с богата история и култура.", Population = 346893, ImageUrl = "/images/plovdiv.jpg" },
                new City { Id = 3, Name = "Велико Търново", Region = "Великотърновска област", Description = "Средновековната столица на България.", Population = 68783, ImageUrl = "/images/tsarevets.jpg" },
                new City { Id = 4, Name = "Варна", Region = "Варненска област", Description = "Морската столица на България.", Population = 336505, ImageUrl = "/images/varna.jpg" },
                new City { Id = 5, Name = "Рила", Region = "Кюстендилска област", Description = "Планински район в подножието на Рила.", Population = 2800, ImageUrl = "/images/rila.jpg" }
            );

            modelBuilder.Entity<Attraction>().HasData(
                new Attraction { Id = 1, Name = "Рилски Манастир", Description = "Най-големият и най-известен православен манастир в България, основан от св. Иван Рилски през 927 г. Обект на ЮНЕСКО.", YearBuilt = 927, EntryFee = 0, ImageUrl = "/images/rila.jpg", Address = "с. Рилски Манастир, 2643", CityId = 5, CategoryId = 3 },
                new Attraction { Id = 2, Name = "Царевец", Description = "Средновековна крепост и символ на Велико Търново, бивша столица на Второто Българско царство.", YearBuilt = 1185, EntryFee = 6, ImageUrl = "/images/tsarevets.jpg", Address = "ул. Иван Вазов, Велико Търново", CityId = 3, CategoryId = 1 },
                new Attraction { Id = 3, Name = "Национален исторически музей", Description = "Най-богатият музей в България с над 650 000 експоната от праисторията до наши дни.", YearBuilt = 1973, EntryFee = 10, ImageUrl = "/images/museum_sofia.jpg", Address = "ул. Витошко лале 16, София", CityId = 1, CategoryId = 4 },
                new Attraction { Id = 4, Name = "Старият Пловдив", Description = "Историческата част на Пловдив с възрожденска архитектура, вписана в ЮНЕСКО.", YearBuilt = 1860, EntryFee = 0, ImageUrl = "/images/plovdiv_old.jpg", Address = "Стар град, Пловдив", CityId = 2, CategoryId = 1 },
                new Attraction { Id = 5, Name = "Варненски Археологически Музей", Description = "Домакин на Варненското златно съкровище — най-старото обработено злато в света.", YearBuilt = 1887, EntryFee = 10, ImageUrl = "/images/varna_museum.jpg", Address = "бул. Мария Луиза 41, Варна", CityId = 4, CategoryId = 5 },
                new Attraction { Id = 6, Name = "Боянска Църква", Description = "Средновековна църква с уникални фрески от 13 век, обект на ЮНЕСКО от 1979 г.", YearBuilt = 1259, EntryFee = 10, ImageUrl = "/images/boyana.jpg", Address = "ул. Боянско езеро 1-3, София", CityId = 1, CategoryId = 3 },
                new Attraction { Id = 7, Name = "Природен парк Витоша", Description = "Природен парк в непосредствена близост до София, любимо място за отдих на гражданите.", YearBuilt = 1934, EntryFee = 0, ImageUrl = "/images/vitosha.jpg", Address = "Витоша, София", CityId = 1, CategoryId = 2 }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, AuthorName = "Иван Петров", Rating = 5, Comment = "Невероятно място! Задължително за посещение.", VisitDate = new DateTime(2024, 6, 15), IsRecommended = true, AttractionId = 1 },
                new Review { Id = 2, AuthorName = "Мария Иванова", Rating = 5, Comment = "Потресаваща архитектура и история.", VisitDate = new DateTime(2024, 7, 20), IsRecommended = true, AttractionId = 1 },
                new Review { Id = 3, AuthorName = "Георги Димитров", Rating = 4, Comment = "Много впечатляващо, особено светлинното шоу вечерта.", VisitDate = new DateTime(2024, 5, 10), IsRecommended = true, AttractionId = 2 },
                new Review { Id = 4, AuthorName = "Елена Стоянова", Rating = 5, Comment = "Богата колекция, чудесен персонал.", VisitDate = new DateTime(2024, 8, 5), IsRecommended = true, AttractionId = 3 },
                new Review { Id = 5, AuthorName = "Петър Николов", Rating = 4, Comment = "Прекрасна разходка из историята на България.", VisitDate = new DateTime(2024, 4, 22), IsRecommended = true, AttractionId = 4 },
                new Review { Id = 6, AuthorName = "Антония Тодорова", Rating = 5, Comment = "Невероятни фрески, уникален обект!", VisitDate = new DateTime(2024, 9, 1), IsRecommended = true, AttractionId = 6 }
            );

            modelBuilder.Entity<Photo>().HasData(
                new Photo { Id = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Rila_Monastery_Bulgaria.jpg/640px-Rila_Monastery_Bulgaria.jpg", Caption = "Главният двор на Рилския Манастир", UploadDate = new DateTime(2024, 1, 10), IsCoverPhoto = true, Photographer = "Николай Вълков", AttractionId = 1 },
                new Photo { Id = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1e/Boyana_Church_2.jpg/640px-Boyana_Church_2.jpg", Caption = "Боянска църква отвън", UploadDate = new DateTime(2024, 2, 15), IsCoverPhoto = true, Photographer = "Мария Костова", AttractionId = 6 },
                new Photo { Id = 3, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b5/Plovdiv_old_town_from_nebet_tepe_1.jpg/640px-Plovdiv_old_town_from_nebet_tepe_1.jpg", Caption = "Улиците на стария Пловдив", UploadDate = new DateTime(2024, 3, 5), IsCoverPhoto = true, Photographer = "Стефан Попов", AttractionId = 4 },
                new Photo { Id = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f4/Vitosha_from_above.jpg/640px-Vitosha_from_above.jpg", Caption = "Върховете на Витоша", UploadDate = new DateTime(2024, 4, 20), IsCoverPhoto = true, Photographer = "Диана Маринова", AttractionId = 7 },
                new Photo { Id = 5, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/26/National_Historical_Museum%2C_Sofia.jpg/640px-National_Historical_Museum%2C_Sofia.jpg", Caption = "Националният исторически музей", UploadDate = new DateTime(2024, 5, 8), IsCoverPhoto = true, Photographer = "Кирил Борисов", AttractionId = 3 }
            );
        }
    }
}
