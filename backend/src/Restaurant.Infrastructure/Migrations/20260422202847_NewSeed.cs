using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NewSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 100.0m, 20.0m, "Tortilla de Harina Grande" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 15.0m, 3.0m, "Frijoles Refritos", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 8.0m, 2.0m, "Queso Chihuahua" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 5.0m, 1.0m, "Queso Manchego" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 4.0m, 1.0m, "Queso Panela", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 3.0m, 0.5m, "Queso Parmesano" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 80.0m, 15.0m, "Pan de Caja", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 50.0m, 10.0m, "Pan Bolillo" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 30.0m, "Croissant", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 360.0m, 60.0m, "Huevo Blanco", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 10.0m, 2.0m, "Masa para Hot Cakes", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 10.0m, 2.0m, "Avena Natural" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 5.0m, 1.0m, "Mayonesa", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 4.0m, 1.0m, "Aceite de Oliva" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 20.0m, 5.0m, "Aceite Vegetal", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 12.0m, 3.0m, "Totopos de Maíz" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 6.0m, 1.0m, "Mantequilla" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 5.0m, 1.0m, "Mermelada de Fresa", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 3.0m, 0.5m, "Croutones" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 20.0m, 5.0m, "Leche Entera", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 10.0m, 2.0m, "Carne de Res Deshebrada" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 22,
                column: "Name",
                value: "Jamón de Pavo");

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "MinimumStockAlert", "Name" },
                values: new object[] { 1.5m, "Tocino Ahumado" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 4.0m, 1.0m, "Carne Seca (Machaca)" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 5.0m, 1.0m, "Salchicha" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 12.0m, 3.0m, "Pechuga de Pollo" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.0m, 3.0m, "Tomate Huaje" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 10.0m, 2.0m, "Aguacate Hass" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.0m, 3.0m, "Lechuga Verde/Orejona" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 8.0m, 2.0m, "Espinaca Fresca" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CurrentStock", "Name" },
                values: new object[] { 10.0m, "Cebolla Blanca" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 3.0m, 0.5m, "Chile Verde (Serrano)", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 4.0m, 1.0m, "Brócoli" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 5.0m, 1.0m, "Pimiento Morrón" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 8.0m, "Nopal Fresco", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 12.0m, 3.0m, "Pepino" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 15.0m, 3.0m, "Zanahoria", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 10.0m, 2.0m, "Betabel", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "MinimumStockAlert", "Name" },
                values: new object[] { 1.0m, "Apio" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 8.0m, 2.0m, "Jícama", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 30.0m, 8.0m, "Naranja" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.0m, 3.0m, "Papaya" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 15.0m, 3.0m, "Melón", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 20.0m, 4.0m, "Sandía", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 8.0m, "Fresa Fresca", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Name", "UnitOfMeasure" },
                values: new object[] { "Mango", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 8.0m, "Guayaba", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Name", "UnitOfMeasure" },
                values: new object[] { "Toronja", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 2.0m, 0.5m, "Aceitunas Negras", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 10.0m, 2.0m, "Salsa Verde" });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "CurrentStock", "IsActive", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[,]
                {
                    { 51, 10.0m, true, 2.0m, "Salsa Roja", "litros" },
                    { 52, 40.0m, true, 10.0m, "Pan Dulce (Pieza)", "pzas" },
                    { 53, 20.0m, true, 5.0m, "Gelatina", "pzas" },
                    { 54, 10.0m, true, 2.0m, "Helado", "litros" },
                    { 55, 100.0m, true, 20.0m, "Bolsitas de Té", "pzas" },
                    { 56, 5.0m, true, 1.0m, "Café Molido", "kg" },
                    { 57, 4.0m, true, 1.0m, "Polvo para Chocolate", "kg" },
                    { 58, 30.0m, true, 6.0m, "Agua Mineral", "litros" }
                });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Proteína a Elección");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Type" },
                values: new object[] { "Pan a Elección", "radio" });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Type" },
                values: new object[] { "Sabor de Té", "radio" });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Tipo de Leche");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Type" },
                values: new object[] { "Extras (Opcionales)", "checkbox" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Pollo");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Res Deshebrada");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Pastor");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 2, "Pan Blanco" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 2, "Pan Integral" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Price" },
                values: new object[] { "Mantequilla", 0.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Manzanilla", 0.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Limón", 0.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Hierbabuena", 0.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 4, "Entera", 0.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 4, "Deslactosada", 5.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 4, "Almendra", 10.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 5, "Extra Tocino", 25.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 5, "Extra Aguacate", 20.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 5, "Huevo Estrellado Extra", 15.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Con mantequilla y mermelada.", "https://images.unsplash.com/photo-1584312217743-4e3575ce3007?w=500", "Pan de Caja Tostado", 25.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Cuernito clásico.", "https://images.unsplash.com/photo-1555507036-ab1f40ce88cb?w=500", "Cuernito", 21.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Proteína a elección, tortilla de harina grande, frijoles, queso chihuahua y chile.", "https://images.unsplash.com/photo-1626700051175-6818013e1d4f?w=500", "Burrito", 120.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Sándwich de pan a elección, jamón y queso.", "https://images.unsplash.com/photo-1528735602780-2552fd46c7af?w=500", "Sándwich Jamón Queso", 62.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Esponjosos y suaves preparados con la mezcla especial de la casa.", "https://images.unsplash.com/photo-1554520735-0a145211ebdf?w=500", "Hot Cakes", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Sándwich de pan a elección, 2 huevos con tocino, mayonesa, tomate y aguacate.", "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=500", "Sándwich Huevo Tocino", 66.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "2 Huevos, pan bolillo, mayonesa, tocino y jamón.", "https://images.unsplash.com/photo-1603048297172-c92544798d5e?w=500", "Torta de Huevo Especial", 120.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Delicioso croissant, crujiente por fuera y suave por dentro, con jamón, queso manchego, tomate, lechuga y mayonesa.", "https://images.unsplash.com/photo-1623341214825-9f4f963727da?w=500", "Croissant Jamón y Queso", 55.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Chilaquiles verdes o rojos.", "https://images.unsplash.com/photo-1640103758156-fcf6ff8c5123?w=500", "Chilaquiles", 116.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "2 Huevos, espinacas, brócoli y pimiento, ensalada verde.", "https://images.unsplash.com/photo-1510693061439-012b0e7740f1?w=500", "Huevos y Omelettes Vegetarianos", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, espinaca, queso panela y frijoles.", "https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=500", "Huevos Light", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, 2 tortillas con aceite, salsa verde, salsa roja y frijoles.", "https://images.unsplash.com/photo-1604908176997-125f25cc6f3d?w=500", "Huevos Divorciados", 112.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, frijoles, salsa y tortilla.", "https://images.unsplash.com/photo-1494597564530-871f2b93ac55?w=500", "Huevos Revueltos", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, 2 tortillas con aceite, salsa roja y frijoles.", "https://images.unsplash.com/photo-1543339308-43e59d6b73a6?w=500", "Huevos Rancheros", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, frijoles, salsa y tortilla.", "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=500", "Huevos Revueltos Mexicana", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, frijoles, salsa y tortillas.", "https://images.unsplash.com/photo-1504754524776-8f4f37790ca0?w=500", "Huevos Estrellados", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, cebolla, chile verde, tomate, frijoles y tortilla.", "https://images.unsplash.com/photo-1484723091791-009ce0356719?w=500", "Huevos Revueltos con Verdura", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos y carne seca, tortillas y salsa.", "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=500", "Huevos Machacado", 116.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos fritos o revueltos, 2 hot cakes, 2 tocinos o salchicha.", "https://images.unsplash.com/photo-1533089860892-a7c6f0a88666?w=500", "Huevos Americanos", 120.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "2 Huevos, tortillas con aceite finamente cortadas, salsa y frijoles.", "https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=500", "Migas Norteñas", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Lechuga verde, orejona, tomate, pollo, queso parmesano, croutones.", "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=500", "Ensalada César", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Jugo de nopal, naranja, papaya, pepino. (Cal 117.5)", "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=500", "Jugo Cactuos", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Jugo de melón, pepino, espinaca. (Cal 71)", "https://images.unsplash.com/photo-1556881286-fc6915169721?w=500", "Jugo Green", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Jugo de betabel, zanahoria, fresa, apio. (Cal 117.5)", "https://images.unsplash.com/photo-1615486171430-801550c604dc?w=500", "Jugo Hasta la Vista", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Jugo de sandía, pepino, nopal, espinaca. (Cal 70.5)", "https://images.unsplash.com/photo-1595981267035-7b04d84b50ad?w=500", "Jugo Hidratante", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de naranja, papaya, espinaca. (Cal 96.5)", "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=500", "Jugo Antiox", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de mango, zanahoria, pepino, apio. (Cal 96.5)", "https://images.unsplash.com/photo-1604152135912-04a022e23696?w=500", "Jugo Tropical", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de guayaba, pepino, espinaca, betabel. (Cal 96.5)", "https://images.unsplash.com/photo-1506802913710-1ce489a2637f?w=500", "Jugo Resfriado", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de melón, espinaca y apio. (Cal 56.5)", "https://images.unsplash.com/photo-1597403491447-3ab08f8e445f?w=500", "Jugo Corazón", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de toronja, nopal, pepino, espinaca, zanahoria.", "https://images.unsplash.com/photo-1610970881699-44a5587ce578?w=500", "Jugo Defensa", 52.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de naranja y papaya.", "https://images.unsplash.com/photo-1621506289937-a8e4df240d0b?w=500", "Jugo Naranja Papaya", 43.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de toronja fresco.", "https://images.unsplash.com/photo-1574558872288-51000632a93c?w=500", "Jugo de Toronja", 43.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Té de sabor a elección.", "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=500", "Té", 20.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Café americano.", "https://images.unsplash.com/photo-1497935586351-b67a49e012bf?w=500", "Café Americano", 16.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Chocolate.", "https://images.unsplash.com/photo-1542990253-0d0f5be5f0ed?w=500", "Chocolate Caliente", 35.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Chocolate.", "https://images.unsplash.com/photo-1553787762-b5f52896d980?w=500", "Chocolate Frío (Chocomilk)", 35.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Leche a elección.", "https://images.unsplash.com/photo-1563636619-e9143da7973b?w=500", "Vaso de Leche", 24.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 3, "Agua mineral.", "https://images.unsplash.com/photo-1560965314-5f40195e2671?w=500", "Agua Mineral", 27.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Selección del día.", "https://images.unsplash.com/photo-1509440159596-0249088772ff?w=500", "Pan Dulce", 21.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Deliciosa gelatina.", "https://images.unsplash.com/photo-1623869033333-e18e860dc6ab?w=500", "Gelatina", 21.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Una gran variedad de helados.", "https://images.unsplash.com/photo-1557142046-c704a3adf364?w=500", "Helado", 26.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 5, "Avena con fruta.", "https://images.unsplash.com/photo-1517673132405-a56a62b18caf?w=500", "Avena", 89.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 5, "Mix de lechugas, tomate, pepino, aceitunas negras, aceite de oliva, limón, sal y pimienta.", "https://images.unsplash.com/photo-1540189549336-e6e99c3679fe?w=500", "Ensalada Griega", 106.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 5, "Jícama, pepino y betabel rayada.", "https://images.unsplash.com/photo-1610832958506-aa56368176cf?w=500", "Fruta o Verdura Rayada", 35.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 7, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 17, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 18, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 9, 2, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 17, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 1, 3, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 2, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 3, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 3, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 21, 3, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 7, 4, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 22, 4, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 4, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 13, 4, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 11, 5, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 17, 5, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 7, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 10, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 6, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 28, 6, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 8, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 7, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 7, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 22, 7, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 13, 7, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 9, 8, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 22, 8, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 4, 8, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 29, 8, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 8, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 9, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 9, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 5, 9 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 9, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 10, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 10, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 33, 10, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 34, 10, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 11, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 11, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 5, 11, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 11, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 12, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 12, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 51, 12, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 12, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 13, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 13, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 51, 13, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 14, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 14, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 51, 14, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 2, 14 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 15, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 15, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 15, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 15, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 16, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 16, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 15, 16, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 17, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 17, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 17, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 17, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 18, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 24, 18 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 51, 18, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 19, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 11, 19, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 19, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 20, 2.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 20, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 51, 20, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 21, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 26, 21 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 6, 21, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 19, 21 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 35, 22, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 41, 22, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 42, 22, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 22, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 43, 23, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 23, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 23, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 38, 24, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 24, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 45, 24, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 24, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 44, 25, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 25, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 35, 25, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 25, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 41, 26, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 42, 26, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 26, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 27, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 27, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 39, 27, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 47, 28, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 28, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 28, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 38, 28, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 43, 29, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 29, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 39, 29, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 48, 30, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 35, 30, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 30, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 30, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 41, 31, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 42, 31, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 48, 32, 0.30m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 58, 32, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 55, 33, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 58, 33, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 56, 34, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 58, 34, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 57, 35, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 20, 35, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 57, 36 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 20, 36, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 20, 37, 0.30m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 57, 37, 0.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 58, 38, 0.35m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 38, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 52, 39, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 17, 39, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 53, 40, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 20, 40, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 54, 41, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 45, 41, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 12, 42, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 45, 42, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 29, 43 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 36, 43 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 27, 43 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 49, 43, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 14, 43, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 40, 44, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 44, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 38, 44, 0.10m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 150.0m, 30.0m, "Pan de Hamburguesa Brioche" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 120.0m, 25.0m, "Carne de Res Angus (200g)", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.5m, 3.0m, "Queso Cheddar" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 12.0m, 2.5m, "Tocino Ahumado" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 20.0m, 5.0m, "Lechuga Francesa", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 18.0m, 4.0m, "Tomate Bola" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 10.0m, 2.0m, "Cebolla Morada", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 80.0m, 15.0m, "Masa para Pizza Artesanal" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 25.0m, "Salsa de Tomate Pomodoro", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 22.0m, 6.0m, "Queso Mozzarella", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 14.0m, 3.0m, "Pepperoni", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 40.0m, 10.0m, "Alitas de Pollo" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 15.0m, 3.0m, "Salsa Búfalo", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 18.0m, 4.0m, "Salsa BBQ Hickory" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 35.0m, 8.0m, "Costillar de Cerdo (Rack)", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 25.0m, 5.0m, "Pechuga de Pollo" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 50.0m, 15.0m, "Papas a la Francesa (Corte Grueso)" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 80.0m, 20.0m, "Aceite de Freír", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 10.0m, 2.0m, "Sal de Mar" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 5.0m, 1.0m, "Pimienta Negra Molida", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 4.0m, 1.0m, "Ajo Entero" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 22,
                column: "Name",
                value: "Champiñones Frescos");

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "MinimumStockAlert", "Name" },
                values: new object[] { 2.0m, "Pimiento Morrón" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 12.0m, 3.0m, "Aguacate Hass" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.0m, 4.0m, "Totopos de Maíz" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 10.0m, 2.0m, "Frijoles Refritos" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 18.0m, 4.0m, "Mezcla de Quesos para Fundir" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 6.0m, 1.5m, "Jalapeños en Escabeche" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 40.0m, 8.0m, "Corte Ribeye (350g)" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.0m, 3.0m, "Filete de Salmón" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CurrentStock", "Name" },
                values: new object[] { 9.0m, "Limón Eureka" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 200.0m, 40.0m, "Tortilla de Harina", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 12.0m, 3.0m, "Mantequilla sin Sal" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 14.0m, 3.0m, "Pasta Penne Rigate" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 10.0m, "Crema Espesa", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 8.0m, 1.5m, "Queso Parmesano Reggiano" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 20.0m, 4.0m, "Helado de Vainilla", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 45.0m, 10.0m, "Brownie de Chocolate Mapeado", "pzas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "MinimumStockAlert", "Name" },
                values: new object[] { 1.5m, "Fresas Frescas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 5.0m, 1.0m, "Salsa de Caramelo", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 15.0m, 3.0m, "Azúcar Blanca" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 20.0m, 5.0m, "Harina de Trigo" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 150.0m, 30.0m, "Cerveza Lager (Barril)", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 100.0m, 20.0m, "Cerveza Stout (Barril)", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 12.0m, "Tequila Reposado", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Name", "UnitOfMeasure" },
                values: new object[] { "Vodka Premium", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CurrentStock", "Name", "UnitOfMeasure" },
                values: new object[] { 10.0m, "Ron Blanco", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Name", "UnitOfMeasure" },
                values: new object[] { "Jarabe Simple", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 40.0m, 8.0m, "Sirope de Cola", "litros" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name" },
                values: new object[] { 60.0m, 12.0m, "Agua Mineral Carbonatada" });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Término de la Carne");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Type" },
                values: new object[] { "Extras de Hamburguesa", "checkbox" });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Type" },
                values: new object[] { "Extras de Pizza", "checkbox" });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Opciones de Bebida");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Type" },
                values: new object[] { "Tamaño de Cerveza", "radio" });

            migrationBuilder.InsertData(
                table: "ModifierGroups",
                columns: new[] { "Id", "Name", "Type" },
                values: new object[] { 6, "Aderezos Extra", "checkbox" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Rojo (Rare)");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Medio Rojo (Medium Rare)");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Medio (Medium)");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 1, "Medio Bien (Medium Well)" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 1, "Bien Cocido (Well Done)" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Price" },
                values: new object[] { "Doble Queso Cheddar", 25.50m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 2, "Tocino Ahumado Extra", 35.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 2, "Huevo Estrellado", 20.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 2, "Rebanadas de Aguacate", 30.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Orilla Rellena de Queso", 45.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Extra Pepperoni", 35.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Champiñones Extra", 25.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Doble Queso Mozzarella", 40.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 4, "Sabor Cola Regular", 0.00m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 4, "Sabor Cola Light", 0.00m });

            migrationBuilder.InsertData(
                table: "ModifierOptions",
                columns: new[] { "Id", "ModifierGroupId", "Name", "Price" },
                values: new object[,]
                {
                    { 16, 4, "Sabor Limón", 0.00m },
                    { 17, 4, "Agua Mineral", 0.00m },
                    { 18, 5, "Pinta (473ml)", 0.00m },
                    { 19, 5, "Tarro Litro", 55.00m },
                    { 20, 5, "Jarra (2 Litros)", 140.00m }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Totopos bañados en mezcla de quesos, frijoles refritos y jalapeños.", "https://images.unsplash.com/photo-1669624272709-c5b91f66b1b7?w=500", "Nachos Grill Supremos", 185.50m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Clásicas alitas bañadas en nuestra salsa búfalo picante.", "https://images.unsplash.com/photo-1527477396000-e27163b481c2?w=500", "Alitas Búfalo (Orden 500g)", 210.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Alitas crujientes con un toque dulce y ahumado de salsa BBQ.", "https://images.unsplash.com/photo-1645371958635-88dd6c8e1be7?w=500", "Alitas BBQ Hickory", 210.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Corte grueso, crujientes por fuera y suaves por dentro.", "https://images.unsplash.com/photo-1576107232684-1279f390859f?w=500", "Papas a la Francesa Clásicas", 95.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Nuestras papas clásicas bañadas en queso fundido y tocino crujiente.", "https://images.unsplash.com/photo-1541592106381-b31e9677c0e5?w=500", "Papas con Queso y Tocino", 145.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Aguacate machacado con tomate, cebolla y limón. Acompañado de totopos.", "https://plus.unsplash.com/premium_photo-1681406689714-57c99866dd29?w=500", "Guacamole Tradicional", 130.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Champiñones frescos salteados en mantequilla, ajo y un toque de limón.", "https://images.unsplash.com/photo-1730043033919-1066b2f9d16c?w=500", "Champiñones al Ajillo", 140.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Mezcla de quesos burbujeantes, servido con tortillas de harina calientes.", "https://images.unsplash.com/photo-1723321113703-40f2f309a024?w=500", "Queso Fundido al Sartén", 160.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Pequeña porción de nuestras famosas costillas para abrir el apetito.", "https://images.unsplash.com/photo-1544025162-d76694265947?w=500", "Costillitas Snack", 195.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Alitas búfalo, papas a la francesa y nachos. Ideal para compartir.", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=500", "Sampler del Grill", 320.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Carne Angus, lechuga, tomate y cebolla morada en pan brioche.", "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=500", "Classic Burger", 190.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Doble porción de queso cheddar y tocino crujiente.", "https://images.unsplash.com/photo-1561758033-f8ff74d6494a?w=500", "Double Cheddar Bacon Burger", 240.50m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Corte jugoso asado a la parrilla con sal de mar y pimienta.", "https://images.unsplash.com/photo-1558030006-450675393462?w=500", "Ribeye al Carbón (350g)", 550.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Costillar de cerdo bañado en salsa BBQ Hickory cocinado a fuego lento.", "https://images.unsplash.com/photo-1529193591184-b1d58069ecdd?w=500", "Rack de Costillas BBQ", 480.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Salsa pomodoro, abundante queso mozzarella y pepperoni.", "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=500", "Pizza Pepperoni Artesanal", 280.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Clásica italiana con pomodoro, queso mozzarella y rodajas de tomate.", "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=500", "Pizza Margarita", 250.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "La favorita de los carnívoros: tocino, pepperoni y trozos de carne.", "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=500", "Pizza MeatLover", 310.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Pechuga marinada y asada, acompañada de vegetales frescos.", "https://images.unsplash.com/photo-1604908176997-125f25cc6f3d?w=500", "Pechuga de Pollo Parrilla", 210.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Pasta en cremosa salsa Alfredo con parmesano y trozos de pollo asado.", "https://images.unsplash.com/photo-1645112411341-6c4fd023714a?w=500", "Pasta Penne Alfredo con Pollo", 230.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Salmón fresco a la parrilla con un toque de limón Eureka.", "https://images.unsplash.com/photo-1485921325833-c519f76c4927?w=500", "Filete de Salmón al Limón", 380.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Pechuga de pollo a la parrilla, queso mozzarella, tomate y lechuga.", "https://images.unsplash.com/photo-1606755962773-d324e0a13086?w=500", "Chicken Burger", 185.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Tiras de Ribeye asadas con pimientos y cebolla morada. Incluye tortillas.", "https://plus.unsplash.com/premium_photo-1723874465750-870e02eca9d4?w=500", "Fajitas de Ribeye", 390.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Pechuga asada con pimientos colorados y cebolla. Servido en sartén caliente.", "https://images.unsplash.com/photo-1689774187968-0e6c29a1d82e?w=500", "Fajitas de Pollo", 260.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Suaves tortillas de harina con Ribeye, aguacate y cebolla asada.", "https://images.unsplash.com/photo-1551504734-5ee1c4a1479b?w=500", "Tacos de Ribeye (3 pzas)", 320.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Pechuga de pollo bañada en salsa de ajo y champiñones.", "https://images.unsplash.com/photo-1598514982205-f36b96d1e8d4?w=500", "Pollo al Ajillo", 240.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Cerveza clara de barril, servida helada.", "https://images.unsplash.com/photo-1608270586620-248524c67de9?w=500", "Cerveza Lager (Tarro)", 85.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Cerveza oscura de barril con notas de café y chocolate.", "https://images.unsplash.com/photo-1643005499783-e1548452f68a?w=500", "Cerveza Stout", 95.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Tequila reposado, limón y un toque de jarabe, escarchada con sal.", "https://images.unsplash.com/photo-1544145945-b4744b209fc2?w=500", "Margarita Clásica", 135.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Ron blanco, limón, menta fresca y fresas maceradas.", "https://images.unsplash.com/photo-1551538827-9c037cb4f32a?w=500", "Mojito de Fresa", 140.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Bebida gasificada servida en vaso con mucho hielo.", "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=500", "Refresco de Cola", 55.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Jugo de limón Eureka fresco con jarabe simple y agua.", "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=500", "Limonada Natural", 60.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Vodka premium con agua mineral carbonatada y limón.", "https://plus.unsplash.com/premium_photo-1668771899398-1cdd763f745e?w=500", "Vodka Tonic", 120.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Agua mineral en vaso escarchado con sal y limón.", "https://images.unsplash.com/photo-1644929848364-cca2fbd64159?w=500", "Agua Mineral Preparada", 65.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Trago de tequila reposado servido sobre hielo.", "https://images.unsplash.com/photo-1549746423-e5fe9cafded8?w=500", "Tequila en las Rocas", 150.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Ron blanco, refresco de cola y un twist de limón.", "https://plus.unsplash.com/premium_photo-1664392087859-815b337c3324?w=500", "Cuba Libre", 110.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 4, "Brownie de chocolate caliente recién horneado.", "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=500", "Brownie Clásico", 110.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 4, "Brownie caliente coronado con helado de vainilla y salsa de caramelo.", "https://images.unsplash.com/photo-1551024506-0bccd828d307?w=500", "Brownie con Helado", 145.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 4, "Tres bolas de nuestro helado premium de vainilla.", "https://images.unsplash.com/photo-1557142046-c704a3adf364?w=500", "Copa de Helado de Vainilla", 90.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Fresas dulces rebanadas, bañadas en crema dulce y azúcar.", "https://images.unsplash.com/photo-1464305795204-6f5bbfc7fb81?w=500", "Fresas Frescas con Crema", 120.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Fresas frescas asadas brevemente y bañadas en salsa de caramelo.", "https://images.unsplash.com/photo-1599034594900-f54069f84a97?w=500", "Fresas Caramelizadas", 135.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { "Postre de chocolate con centro líquido, acompañado de helado.", "https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=500", "Volcán de Chocolate", 160.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 4, "Helado de vainilla con trozos de brownie y abundante caramelo.", "https://images.unsplash.com/photo-1706251110069-c89b7dd5a36b?w=500", "Sundae Caramel", 130.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 4, "Batido espeso de helado de vainilla y leche.", "https://plus.unsplash.com/premium_photo-1695868328902-b8a3b093da74?w=500", "Malteada de Vainilla", 115.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 4, "Masa dulce horneada al momento con trozos de chocolate.", "https://images.unsplash.com/photo-1499636136210-6f4ee915583e?w=500", "Galleta Gigante en Sartén", 150.00m });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 45, 4, "Bola de helado de vainilla sumergida en refresco de cola.", "https://images.unsplash.com/photo-1560008581-09826d1de69e?w=500", true, "Helado Flotante", 105.00m, 0 },
                    { 46, 5, "Mezcla de lechuga, tomate, cebolla morada y champiñones frescos.", "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=500", true, "Ensalada del Huerto", 140.00m, 0 },
                    { 47, 5, "Champiñones asados con pimiento y cebolla en tortilla de harina.", "https://images.unsplash.com/photo-1505253716362-afaea1d3d1af?w=500", true, "Tacos de Portobello Veganos", 165.00m, 0 },
                    { 48, 5, "Masa artesanal, salsa pomodoro, champiñones, pimientos y tomate (Sin Queso).", "https://images.unsplash.com/photo-1511689660979-10d2b1aada49?w=500", true, "Pizza Vegana Grill", 220.00m, 0 },
                    { 49, 5, "Cebolla, pimientos colorados y champiñones asados. Servido con guacamole.", "https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=500", true, "Fajitas Veganas al Sartén", 190.00m, 0 },
                    { 50, 5, "Porción grande de nuestro guacamole tradicional, 100% plant-based.", "https://plus.unsplash.com/premium_photo-1681406689585-0b0c2e02ec44?w=500", true, "Guacamole con Totopos (Extra)", 180.00m, 0 }
                });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 25, 0.30m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 27, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 26, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 28, 1, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 12, 0.50m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 13, 2, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 12, 0.50m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 14, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 17, 4, 0.35m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 19, 4, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 17, 5, 0.35m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 5, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 5, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 24, 6, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 6, 6, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 7, 6, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 31, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 25, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 22, 7, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 21, 7, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 33, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 8, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 8, 3.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 15, 9, 0.50m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 14, 9, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 12, 10, 0.30m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 17, 10, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 25, 10, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 27, 10, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 1, 11, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 11, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 5, 11, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 6, 11 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 1, 12, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 12, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 3, 12, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 4, 12, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 29, 13, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 19, 13, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 20, 13, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 15, 14, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 14, 14, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 8, 15, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 9, 15, 0.12m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 15, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 11, 15, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 8, 16, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 9, 16, 0.12m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 16, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 6, 16, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 8, 17, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 10, 17, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 11, 17 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 4, 17, 0.08m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 18, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 18, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 34, 19, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 35, 19, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 36, 19, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 19, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 30, 20, 0.22m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 20, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 33, 20, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 1, 21, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 21, 0.18m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 10, 21 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 29, 22, 0.50m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 22, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 22, 4.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 23, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 23, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 23, 4.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 24, 3.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 24, 0.50m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 24, 24 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 16, 25, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 21, 25 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 22, 25, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 43, 26, 0.35m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 26, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 44, 27, 0.35m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 19, 27, 0.005m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 45, 28, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 28, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 48, 28, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 19, 28, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 47, 29, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 29, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 48, 29, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 29, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 49, 30, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 30, 0.30m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 31, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 48, 31, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 31, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 32, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 32, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 33, 0.35m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 33, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 19, 33, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 45, 34, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 34, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 47, 35, 0.06m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 49, 35, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 35, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 31, 35, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 38, 36, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 41, 36, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 38, 37, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 40, 37, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 38, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 40, 38, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 39, 39, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 35, 39, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 41, 39, 0.02m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 39, 40, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 40, 40, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 33, 40, 0.01m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 42, 41, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 33, 41 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 41, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 42, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 38, 42, 0.50m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 40, 42, 0.04m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 43, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 35, 43, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 42, 44, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 33, 44, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 41, 44, 0.03m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 37, 45, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 49, 45, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 50, 45, 0.20m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 5, 46, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 6, 46 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 7, 46 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "IngredientId", "ProductId" },
                values: new object[] { 22, 46 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 32, 47, 3.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 22, 47, 0.15m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 23, 47, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 8, 48, 1.00m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 9, 48, 0.15m });

            migrationBuilder.InsertData(
                table: "ModifierOptions",
                columns: new[] { "Id", "ModifierGroupId", "Name", "Price" },
                values: new object[,]
                {
                    { 21, 6, "Aderezo Ranch", 15.00m },
                    { 22, 6, "Aderezo Blue Cheese", 15.00m },
                    { 23, 6, "Extra Salsa BBQ", 12.00m },
                    { 24, 6, "Extra Salsa Búfalo", 12.00m },
                    { 25, 6, "Dip de Queso Caliente", 25.00m }
                });

            migrationBuilder.InsertData(
                table: "RecipeDetails",
                columns: new[] { "Id", "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[,]
                {
                    { 144, 22, 48, 0.10m },
                    { 145, 23, 48, 0.10m },
                    { 146, 22, 49, 0.20m },
                    { 147, 23, 49, 0.15m },
                    { 148, 7, 49, 0.10m },
                    { 149, 24, 49, 0.10m },
                    { 150, 24, 50, 0.40m },
                    { 151, 6, 50, 0.10m },
                    { 152, 25, 50, 0.20m }
                });
        }
    }
}
