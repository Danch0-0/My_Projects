using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Daniel_Kebapchiev_11e.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ColorCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsNatural = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Population = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attractions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    YearBuilt = table.Column<int>(type: "int", nullable: false),
                    EntryFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attractions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attractions_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attractions_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Photos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCoverPhoto = table.Column<bool>(type: "bit", nullable: false),
                    Photographer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AttractionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Photos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Photos_Attractions_AttractionId",
                        column: x => x.AttractionId,
                        principalTable: "Attractions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRecommended = table.Column<bool>(type: "bit", nullable: false),
                    AttractionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Attractions_AttractionId",
                        column: x => x.AttractionId,
                        principalTable: "Attractions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "ColorCode", "Description", "IconClass", "IsNatural", "Name" },
                values: new object[,]
                {
                    { 1, "#8B4513", "Исторически паметници и обекти", "bi-bank", false, "Исторически" },
                    { 2, "#228B22", "Природни забележителности и паркове", "bi-tree", true, "Природни" },
                    { 3, "#DAA520", "Църкви, манастири и свети места", "bi-buildings", false, "Религиозни" },
                    { 4, "#4169E1", "Музеи и галерии", "bi-easel", false, "Музеи" },
                    { 5, "#8B008B", "Археологически обекти и разкопки", "bi-gem", false, "Археологически" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Population", "Region" },
                values: new object[,]
                {
                    { 1, "Столицата на България, един от най-старите градове в Европа.", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/46/Sofia_-_panoramio_%28557%29.jpg/1280px-Sofia_-_panoramio_%28557%29.jpg", "София", 1307439, "Софийска област" },
                    { 2, "Вторият по големина град в България, с богата история и култура.", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Plovdiv_old_town_2.jpg/1280px-Plovdiv_old_town_2.jpg", "Пловдив", 346893, "Пловдивска област" },
                    { 3, "Средновековната столица на България.", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Tsarevets_2.JPG/1280px-Tsarevets_2.JPG", "Велико Търново", 68783, "Великотърновска област" },
                    { 4, "Морската столица на България.", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/99/Varna_Sea_Garden.jpg/1280px-Varna_Sea_Garden.jpg", "Варна", 336505, "Варненска област" },
                    { 5, "Планински град в подножието на Рила.", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Rila_Monastery_2.jpg/1280px-Rila_Monastery_2.jpg", "Рила", 2800, "Кюстендилска област" }
                });

            migrationBuilder.InsertData(
                table: "Attractions",
                columns: new[] { "Id", "Address", "CategoryId", "CityId", "Description", "EntryFee", "ImageUrl", "Name", "YearBuilt" },
                values: new object[,]
                {
                    { 1, "с. Рилски Манастир, 2643", 3, 5, "Най-големият и най-известен православен манастир в България, основан от св. Иван Рилски.", 0m, "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Rila_Monastery_2.jpg/1280px-Rila_Monastery_2.jpg", "Рилски Манастир", 927 },
                    { 2, "ул. Иван Вазов, Велико Търново", 1, 3, "Средновековна крепост и символ на Велико Търново, бивша столица на Второто Българско царство.", 6m, "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Tsarevets_2.JPG/1280px-Tsarevets_2.JPG", "Царевец", 1185 },
                    { 3, "ул. Витошко лале 16, София", 4, 1, "Най-богатият музей в България с над 650 000 експоната.", 10m, "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2d/National_Historical_Museum_Sofia.jpg/1280px-National_Historical_Museum_Sofia.jpg", "Национален исторически музей", 1973 },
                    { 4, "Стар град, Пловдив", 1, 2, "Историческата част на Пловдив с възрожденска архитектура, вписана в ЮНЕСКО.", 0m, "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Plovdiv_old_town_2.jpg/1280px-Plovdiv_old_town_2.jpg", "Старият Пловдив", 1860 },
                    { 5, "бул. Мария Луиза 41, Варна", 5, 4, "Домакин на Варненското златно съкровище - най-старото обработено злато в света.", 10m, "https://upload.wikimedia.org/wikipedia/commons/thumb/9/99/Varna_Archaeological_Museum.jpg/1280px-Varna_Archaeological_Museum.jpg", "Варненски Археологически Музей", 1887 },
                    { 6, "ул. Боянско езеро 1-3, София", 3, 1, "Средновековна църква с уникални фрески от 13 век, обект на ЮНЕСКО.", 10m, "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/Boyana_Church_2.jpg/1280px-Boyana_Church_2.jpg", "Боянска Църква", 1259 },
                    { 7, "Витоша, София", 2, 1, "Природен парк в непосредствена близост до София, любимо място за отдих.", 0m, "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5e/Vitosha.jpg/1280px-Vitosha.jpg", "Природен парк Витоша", 1934 }
                });

            migrationBuilder.InsertData(
                table: "Photos",
                columns: new[] { "Id", "AttractionId", "Caption", "ImageUrl", "IsCoverPhoto", "Photographer", "UploadDate" },
                values: new object[,]
                {
                    { 1, 1, "Главният двор на Рилския Манастир", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Rila_Monastery_2.jpg/1280px-Rila_Monastery_2.jpg", true, "Николай Вълков", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, "Крепостта Царевец при залез", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Tsarevets_2.JPG/1280px-Tsarevets_2.JPG", true, "Мария Костова", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 4, "Улиците на стария Пловдив", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Plovdiv_old_town_2.jpg/1280px-Plovdiv_old_town_2.jpg", true, "Стефан Попов", new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 6, "Боянска църква отвън", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/Boyana_Church_2.jpg/1280px-Boyana_Church_2.jpg", true, "Диана Маринова", new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 7, "Върховете на Витоша", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5e/Vitosha.jpg/1280px-Vitosha.jpg", true, "Кирил Борисов", new DateTime(2024, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "AttractionId", "AuthorName", "Comment", "IsRecommended", "Rating", "VisitDate" },
                values: new object[,]
                {
                    { 1, 1, "Иван Петров", "Невероятно място! Задължително за посещение.", true, 5, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, "Мария Иванова", "Потресаваща архитектура и история.", true, 5, new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 2, "Георги Димитров", "Много впечатляващо, особено светлинното шоу вечерта.", true, 4, new DateTime(2024, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 3, "Елена Стоянова", "Богата колекция, чудесен персонал.", true, 5, new DateTime(2024, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 4, "Петър Николов", "Прекрасна разходка из историята на България.", true, 4, new DateTime(2024, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 6, "Антония Тодорова", "Невероятни фрески, уникален обект!", true, 5, new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attractions_CategoryId",
                table: "Attractions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Attractions_CityId",
                table: "Attractions",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Photos_AttractionId",
                table: "Photos",
                column: "AttractionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_AttractionId",
                table: "Reviews",
                column: "AttractionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Photos");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Attractions");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
