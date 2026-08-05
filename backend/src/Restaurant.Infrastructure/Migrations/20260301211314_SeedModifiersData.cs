using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedModifiersData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ModifierGroups",
                columns: new[] { "Id", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "Término de la carne", "radio" },
                    { 2, "Quitar Ingredientes", "checkbox" },
                    { 3, "Extras con costo", "checkbox" }
                });

            migrationBuilder.InsertData(
                table: "ModifierOptions",
                columns: new[] { "Id", "ModifierGroupId", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Rojo", 0m },
                    { 2, 1, "Medio", 0m },
                    { 3, 1, "Bien cocido", 0m },
                    { 4, 2, "Sin Cebolla", 0m },
                    { 5, 2, "Sin Tomate", 0m },
                    { 6, 2, "Sin Aderezo", 0m },
                    { 7, 3, "Extra Queso", 15m },
                    { 8, 3, "Extra Tocino", 20m },
                    { 9, 3, "Extra Carne", 40m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
