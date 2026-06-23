using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Daniel_Kebapchiev_11e.Migrations
{
    /// <inheritdoc />
    public partial class UpdateImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Най-големият и най-известен православен манастир в България, основан от св. Иван Рилски през 927 г. Обект на ЮНЕСКО.", "https://images.unsplash.com/photo-1566438480900-0609be27a4be?w=800" });

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1548013146-72479768bada?w=800");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1554907984-15263bfd63bd?w=800");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1513635269975-59663e0ac1ad?w=800");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Домакин на Варненското златно съкровище — най-старото обработено злато в света.", "https://images.unsplash.com/photo-1565060169194-19fabf63012c?w=800" });

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1519302959554-a75be0afc82a?w=800");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Природен парк в непосредствена близост до София, любимо място за отдих на гражданите.", "https://images.unsplash.com/photo-1501854140801-50d01698950b?w=800" });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?w=800");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1523050854058-8df90110c9f1?w=800");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=800");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Планински район в подножието на Рила.", "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=800" });

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1566438480900-0609be27a4be?w=800");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1548013146-72479768bada?w=800");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1513635269975-59663e0ac1ad?w=800");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1519302959554-a75be0afc82a?w=800");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1501854140801-50d01698950b?w=800");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Най-големият и най-известен православен манастир в България, основан от св. Иван Рилски.", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Rila_Monastery_2.jpg/1280px-Rila_Monastery_2.jpg" });

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Tsarevets_2.JPG/1280px-Tsarevets_2.JPG");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2d/National_Historical_Museum_Sofia.jpg/1280px-National_Historical_Museum_Sofia.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Plovdiv_old_town_2.jpg/1280px-Plovdiv_old_town_2.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Домакин на Варненското златно съкровище - най-старото обработено злато в света.", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/99/Varna_Archaeological_Museum.jpg/1280px-Varna_Archaeological_Museum.jpg" });

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/Boyana_Church_2.jpg/1280px-Boyana_Church_2.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Природен парк в непосредствена близост до София, любимо място за отдих.", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5e/Vitosha.jpg/1280px-Vitosha.jpg" });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/4/46/Sofia_-_panoramio_%28557%29.jpg/1280px-Sofia_-_panoramio_%28557%29.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Plovdiv_old_town_2.jpg/1280px-Plovdiv_old_town_2.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Tsarevets_2.JPG/1280px-Tsarevets_2.JPG");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/9/99/Varna_Sea_Garden.jpg/1280px-Varna_Sea_Garden.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Планински град в подножието на Рила.", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Rila_Monastery_2.jpg/1280px-Rila_Monastery_2.jpg" });

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Rila_Monastery_2.jpg/1280px-Rila_Monastery_2.jpg");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3b/Tsarevets_2.JPG/1280px-Tsarevets_2.JPG");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/8/87/Plovdiv_old_town_2.jpg/1280px-Plovdiv_old_town_2.jpg");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/Boyana_Church_2.jpg/1280px-Boyana_Church_2.jpg");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5e/Vitosha.jpg/1280px-Vitosha.jpg");
        }
    }
}
