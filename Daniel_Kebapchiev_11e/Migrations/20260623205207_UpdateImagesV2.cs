using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Daniel_Kebapchiev_11e.Migrations
{
    /// <inheritdoc />
    public partial class UpdateImagesV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "EntryFee",
                table: "Attractions",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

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
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Най-богатият музей в България с над 650 000 експоната от праисторията до наши дни.", "https://upload.wikimedia.org/wikipedia/commons/thumb/2/26/National_Historical_Museum%2C_Sofia.jpg/640px-National_Historical_Museum%2C_Sofia.jpg" });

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
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Средновековна църква с уникални фрески от 13 век, обект на ЮНЕСКО от 1979 г.", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1e/Boyana_Church_2.jpg/640px-Boyana_Church_2.jpg" });

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f4/Vitosha_from_above.jpg/640px-Vitosha_from_above.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "IconClass",
                value: "bi-brightness-high");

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

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Rila_Monastery_Bulgaria.jpg/640px-Rila_Monastery_Bulgaria.jpg");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AttractionId", "Caption", "ImageUrl" },
                values: new object[] { 6, "Боянска църква отвън", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1e/Boyana_Church_2.jpg/640px-Boyana_Church_2.jpg" });

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b5/Plovdiv_old_town_from_nebet_tepe_1.jpg/640px-Plovdiv_old_town_from_nebet_tepe_1.jpg");

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttractionId", "Caption", "ImageUrl" },
                values: new object[] { 7, "Върховете на Витоша", "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f4/Vitosha_from_above.jpg/640px-Vitosha_from_above.jpg" });

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttractionId", "Caption", "ImageUrl" },
                values: new object[] { 3, "Националният исторически музей", "https://upload.wikimedia.org/wikipedia/commons/thumb/2/26/National_Historical_Museum%2C_Sofia.jpg/640px-National_Historical_Museum%2C_Sofia.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "EntryFee",
                table: "Attractions",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1566438480900-0609be27a4be?w=800");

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
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Най-богатият музей в България с над 650 000 експоната.", "https://images.unsplash.com/photo-1554907984-15263bfd63bd?w=800" });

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
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1565060169194-19fabf63012c?w=800");

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Средновековна църква с уникални фрески от 13 век, обект на ЮНЕСКО.", "https://images.unsplash.com/photo-1519302959554-a75be0afc82a?w=800" });

            migrationBuilder.UpdateData(
                table: "Attractions",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1501854140801-50d01698950b?w=800");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "IconClass",
                value: "bi-buildings");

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
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=800");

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
                columns: new[] { "AttractionId", "Caption", "ImageUrl" },
                values: new object[] { 2, "Крепостта Царевец при залез", "https://images.unsplash.com/photo-1548013146-72479768bada?w=800" });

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
                columns: new[] { "AttractionId", "Caption", "ImageUrl" },
                values: new object[] { 6, "Боянска църква отвън", "https://images.unsplash.com/photo-1519302959554-a75be0afc82a?w=800" });

            migrationBuilder.UpdateData(
                table: "Photos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttractionId", "Caption", "ImageUrl" },
                values: new object[] { 7, "Върховете на Витоша", "https://images.unsplash.com/photo-1501854140801-50d01698950b?w=800" });
        }
    }
}
