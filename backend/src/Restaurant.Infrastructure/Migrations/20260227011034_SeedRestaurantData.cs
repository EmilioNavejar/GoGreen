using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedRestaurantData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "CurrentStock", "IsActive", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[,]
                {
                    { 1, 50m, true, 10m, "Masa de Pizza", "Piezas" },
                    { 2, 15.5m, true, 5m, "Queso Mozzarella", "Kg" },
                    { 3, 8.0m, true, 2m, "Pepperoni", "Kg" },
                    { 4, 20.0m, true, 5m, "Carne de Res", "Kg" },
                    { 5, 100m, true, 20m, "Pan de Hamburguesa", "Piezas" },
                    { 6, 5.0m, true, 1.5m, "Tocino", "Kg" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 2, "Clásica con extra queso", "", true, "Pizza Pepperoni", 250m, 0 },
                    { 2, 2, "Doble carne y tocino crujiente", "", true, "Hamburguesa con Tocino", 180m, 0 },
                    { 3, 3, "Lata 355ml", "", true, "Refresco de Cola", 45m, 120 },
                    { 4, 3, "Botella 355ml", "", true, "Cerveza Artesanal", 85m, 60 }
                });

            migrationBuilder.InsertData(
                table: "RecipeDetails",
                columns: new[] { "Id", "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[,]
                {
                    { 1, 1, 1, 1m },
                    { 2, 2, 1, 0.30m },
                    { 3, 3, 1, 0.15m },
                    { 4, 5, 2, 1m },
                    { 5, 4, 2, 0.25m },
                    { 6, 6, 2, 0.05m },
                    { 7, 2, 2, 0.05m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
