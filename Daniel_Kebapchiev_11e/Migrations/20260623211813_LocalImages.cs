using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Daniel_Kebapchiev_11e.Migrations
{
    /// <inheritdoc />
    public partial class LocalImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/rila.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/tsarevets.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/museum_sofia.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/plovdiv_old.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/images/varna_museum.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "/images/boyana.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/images/vitosha.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/sofia.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/plovdiv.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/tsarevets.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/varna.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/images/rila.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Rila_Monastery_Bulgaria.jpg/640px-Rila_Monastery_Bulgaria.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/5/cinquieme/Tsarevets_Bulgaria.jpg/640px-Tsarevets_Bulgaria.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/2/26/National_Historical_Museum%2C_Sofia.jpg/640px-National_Historical_Museum%2C_Sofia.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b5/Plovdiv_old_town_from_nebet_tepe_1.jpg/640px-Plovdiv_old_town_from_nebet_tepe_1.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4e/Varna_seaside.jpg/640px-Varna_seaside.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1e/Boyana_Church_2.jpg/640px-Boyana_Church_2.jpg");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f4/Vitosha_from_above.jpg/640px-Vitosha_from_above.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/5/54/Sofia_-_Bulgaria_%2810%29.jpg/640px-Sofia_-_Bulgaria_%2810%29.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b5/Plovdiv_old_town_from_nebet_tepe_1.jpg/640px-Plovdiv_old_town_from_nebet_tepe_1.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/Veliko_Tarnovo_Asenevtsi_monument.jpg/640px-Veliko_Tarnovo_Asenevtsi_monument.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4e/Varna_seaside.jpg/640px-Varna_seaside.jpg");

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Rila_Monastery_Bulgaria.jpg/640px-Rila_Monastery_Bulgaria.jpg");
        }
    }
}
