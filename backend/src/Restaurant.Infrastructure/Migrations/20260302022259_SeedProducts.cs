using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 150.0m, 30.0m, "Pan de Hamburguesa Brioche", "pzas" });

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
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 15.5m, 3.0m, "Queso Cheddar", "kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 12.0m, 2.5m, "Tocino Ahumado", "kg" });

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
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 18.0m, 4.0m, "Tomate Bola", "kg" });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "CurrentStock", "IsActive", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[,]
                {
                    { 7, 10.0m, true, 2.0m, "Cebolla Morada", "kg" },
                    { 8, 80.0m, true, 15.0m, "Masa para Pizza Artesanal", "pzas" },
                    { 9, 25.0m, true, 5.0m, "Salsa de Tomate Pomodoro", "litros" },
                    { 10, 22.0m, true, 6.0m, "Queso Mozzarella", "kg" },
                    { 11, 14.0m, true, 3.0m, "Pepperoni", "kg" },
                    { 12, 40.0m, true, 10.0m, "Alitas de Pollo", "kg" },
                    { 13, 15.0m, true, 3.0m, "Salsa Búfalo", "litros" },
                    { 14, 18.0m, true, 4.0m, "Salsa BBQ Hickory", "litros" },
                    { 15, 35.0m, true, 8.0m, "Costillar de Cerdo (Rack)", "pzas" },
                    { 16, 25.0m, true, 5.0m, "Pechuga de Pollo", "kg" },
                    { 17, 50.0m, true, 15.0m, "Papas a la Francesa (Corte Grueso)", "kg" },
                    { 18, 80.0m, true, 20.0m, "Aceite de Freír", "litros" },
                    { 19, 10.0m, true, 2.0m, "Sal de Mar", "kg" },
                    { 20, 5.0m, true, 1.0m, "Pimienta Negra Molida", "kg" },
                    { 21, 4.0m, true, 1.0m, "Ajo Entero", "kg" },
                    { 22, 8.0m, true, 2.0m, "Champiñones Frescos", "kg" },
                    { 23, 7.0m, true, 2.0m, "Pimiento Morrón", "kg" },
                    { 24, 12.0m, true, 3.0m, "Aguacate Hass", "kg" },
                    { 25, 15.0m, true, 4.0m, "Totopos de Maíz", "kg" },
                    { 26, 10.0m, true, 2.0m, "Frijoles Refritos", "kg" },
                    { 27, 18.0m, true, 4.0m, "Mezcla de Quesos para Fundir", "kg" },
                    { 28, 6.0m, true, 1.5m, "Jalapeños en Escabeche", "kg" },
                    { 29, 40.0m, true, 8.0m, "Corte Ribeye (350g)", "pzas" },
                    { 30, 15.0m, true, 3.0m, "Filete de Salmón", "kg" },
                    { 31, 9.0m, true, 2.0m, "Limón Eureka", "kg" },
                    { 32, 200.0m, true, 40.0m, "Tortilla de Harina", "pzas" },
                    { 33, 12.0m, true, 3.0m, "Mantequilla sin Sal", "kg" },
                    { 34, 14.0m, true, 3.0m, "Pasta Penne Rigate", "kg" },
                    { 35, 10.0m, true, 2.0m, "Crema Espesa", "litros" },
                    { 36, 8.0m, true, 1.5m, "Queso Parmesano Reggiano", "kg" },
                    { 37, 20.0m, true, 4.0m, "Helado de Vainilla", "litros" },
                    { 38, 45.0m, true, 10.0m, "Brownie de Chocolate Mapeado", "pzas" },
                    { 39, 6.0m, true, 1.5m, "Fresas Frescas", "kg" },
                    { 40, 5.0m, true, 1.0m, "Salsa de Caramelo", "litros" },
                    { 41, 15.0m, true, 3.0m, "Azúcar Blanca", "kg" },
                    { 42, 20.0m, true, 5.0m, "Harina de Trigo", "kg" },
                    { 43, 150.0m, true, 30.0m, "Cerveza Lager (Barril)", "litros" },
                    { 44, 100.0m, true, 20.0m, "Cerveza Stout (Barril)", "litros" },
                    { 45, 12.0m, true, 2.0m, "Tequila Reposado", "litros" },
                    { 46, 10.0m, true, 2.0m, "Vodka Premium", "litros" },
                    { 47, 10.0m, true, 2.0m, "Ron Blanco", "litros" },
                    { 48, 15.0m, true, 3.0m, "Jarabe Simple", "litros" },
                    { 49, 40.0m, true, 8.0m, "Sirope de Cola", "litros" },
                    { 50, 60.0m, true, 12.0m, "Agua Mineral Carbonatada", "litros" }
                });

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
                column: "Name",
                value: "Extras de Hamburguesa");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Extras de Pizza");

            migrationBuilder.InsertData(
                table: "ModifierGroups",
                columns: new[] { "Id", "Name", "Type" },
                values: new object[,]
                {
                    { 4, "Opciones de Bebida", "radio" },
                    { 5, "Tamaño de Cerveza", "radio" },
                    { 6, "Aderezos Extra", "checkbox" }
                });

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
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 2, "Huevo Estrellado" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 2, "Rebanadas de Aguacate", 30.00m });

            migrationBuilder.InsertData(
                table: "ModifierOptions",
                columns: new[] { "Id", "ModifierGroupId", "Name", "Price" },
                values: new object[,]
                {
                    { 10, 3, "Orilla Rellena de Queso", 45.00m },
                    { 11, 3, "Extra Pepperoni", 35.00m },
                    { 12, 3, "Champiñones Extra", 25.00m },
                    { 13, 3, "Doble Queso Mozzarella", 40.00m }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Totopos bañados en mezcla de quesos, frijoles refritos y jalapeños.", "https://images.unsplash.com/photo-1669624272709-c5b91f66b1b7?w=500", "Nachos Grill Supremos", 185.50m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 1, "Clásicas alitas bañadas en nuestra salsa búfalo picante.", "https://images.unsplash.com/photo-1527477396000-e27163b481c2?w=500", "Alitas Búfalo (Orden 500g)", 210.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[] { 1, "Alitas crujientes con un toque dulce y ahumado de salsa BBQ.", "https://images.unsplash.com/photo-1645371958635-88dd6c8e1be7?w=500", "Alitas BBQ Hickory", 210.00m, 0 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[] { 1, "Corte grueso, crujientes por fuera y suaves por dentro.", "https://images.unsplash.com/photo-1576107232684-1279f390859f?w=500", "Papas a la Francesa Clásicas", 95.00m, 0 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 5, 1, "Nuestras papas clásicas bañadas en queso fundido y tocino crujiente.", "https://images.unsplash.com/photo-1541592106381-b31e9677c0e5?w=500", true, "Papas con Queso y Tocino", 145.00m, 0 },
                    { 6, 1, "Aguacate machacado con tomate, cebolla y limón. Acompañado de totopos.", "https://plus.unsplash.com/premium_photo-1681406689714-57c99866dd29?w=500", true, "Guacamole Tradicional", 130.00m, 0 },
                    { 7, 1, "Champiñones frescos salteados en mantequilla, ajo y un toque de limón.", "https://images.unsplash.com/photo-1730043033919-1066b2f9d16c?w=500", true, "Champiñones al Ajillo", 140.00m, 0 },
                    { 8, 1, "Mezcla de quesos burbujeantes, servido con tortillas de harina calientes.", "https://images.unsplash.com/photo-1723321113703-40f2f309a024?w=500", true, "Queso Fundido al Sartén", 160.00m, 0 },
                    { 9, 1, "Pequeña porción de nuestras famosas costillas para abrir el apetito.", "https://images.unsplash.com/photo-1544025162-d76694265947?w=500", true, "Costillitas Snack", 195.00m, 0 },
                    { 10, 1, "Alitas búfalo, papas a la francesa y nachos. Ideal para compartir.", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=500", true, "Sampler del Grill", 320.00m, 0 },
                    { 11, 2, "Carne Angus, lechuga, tomate y cebolla morada en pan brioche.", "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=500", true, "Classic Burger", 190.00m, 0 },
                    { 12, 2, "Doble porción de queso cheddar y tocino crujiente.", "https://images.unsplash.com/photo-1561758033-f8ff74d6494a?w=500", true, "Double Cheddar Bacon Burger", 240.50m, 0 },
                    { 13, 2, "Corte jugoso asado a la parrilla con sal de mar y pimienta.", "https://images.unsplash.com/photo-1558030006-450675393462?w=500", true, "Ribeye al Carbón (350g)", 550.00m, 0 },
                    { 14, 2, "Costillar de cerdo bañado en salsa BBQ Hickory cocinado a fuego lento.", "https://images.unsplash.com/photo-1529193591184-b1d58069ecdd?w=500", true, "Rack de Costillas BBQ", 480.00m, 0 },
                    { 15, 2, "Salsa pomodoro, abundante queso mozzarella y pepperoni.", "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=500", true, "Pizza Pepperoni Artesanal", 280.00m, 0 },
                    { 16, 2, "Clásica italiana con pomodoro, queso mozzarella y rodajas de tomate.", "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=500", true, "Pizza Margarita", 250.00m, 0 },
                    { 17, 2, "La favorita de los carnívoros: tocino, pepperoni y trozos de carne.", "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=500", true, "Pizza MeatLover", 310.00m, 0 },
                    { 18, 2, "Pechuga marinada y asada, acompañada de vegetales frescos.", "https://images.unsplash.com/photo-1604908176997-125f25cc6f3d?w=500", true, "Pechuga de Pollo Parrilla", 210.00m, 0 },
                    { 19, 2, "Pasta en cremosa salsa Alfredo con parmesano y trozos de pollo asado.", "https://images.unsplash.com/photo-1645112411341-6c4fd023714a?w=500", true, "Pasta Penne Alfredo con Pollo", 230.00m, 0 },
                    { 20, 2, "Salmón fresco a la parrilla con un toque de limón Eureka.", "https://images.unsplash.com/photo-1485921325833-c519f76c4927?w=500", true, "Filete de Salmón al Limón", 380.00m, 0 },
                    { 21, 2, "Pechuga de pollo a la parrilla, queso mozzarella, tomate y lechuga.", "https://images.unsplash.com/photo-1606755962773-d324e0a13086?w=500", true, "Chicken Burger", 185.00m, 0 },
                    { 22, 2, "Tiras de Ribeye asadas con pimientos y cebolla morada. Incluye tortillas.", "https://plus.unsplash.com/premium_photo-1723874465750-870e02eca9d4?w=500", true, "Fajitas de Ribeye", 390.00m, 0 },
                    { 23, 2, "Pechuga asada con pimientos colorados y cebolla. Servido en sartén caliente.", "https://images.unsplash.com/photo-1689774187968-0e6c29a1d82e?w=500", true, "Fajitas de Pollo", 260.00m, 0 },
                    { 24, 2, "Suaves tortillas de harina con Ribeye, aguacate y cebolla asada.", "https://images.unsplash.com/photo-1551504734-5ee1c4a1479b?w=500", true, "Tacos de Ribeye (3 pzas)", 320.00m, 0 },
                    { 25, 2, "Pechuga de pollo bañada en salsa de ajo y champiñones.", "https://images.unsplash.com/photo-1598514982205-f36b96d1e8d4?w=500", true, "Pollo al Ajillo", 240.00m, 0 },
                    { 26, 3, "Cerveza clara de barril, servida helada.", "https://images.unsplash.com/photo-1608270586620-248524c67de9?w=500", true, "Cerveza Lager (Tarro)", 85.00m, 0 },
                    { 27, 3, "Cerveza oscura de barril con notas de café y chocolate.", "https://images.unsplash.com/photo-1643005499783-e1548452f68a?w=500", true, "Cerveza Stout", 95.00m, 0 },
                    { 28, 3, "Tequila reposado, limón y un toque de jarabe, escarchada con sal.", "https://images.unsplash.com/photo-1544145945-b4744b209fc2?w=500", true, "Margarita Clásica", 135.00m, 0 },
                    { 29, 3, "Ron blanco, limón, menta fresca y fresas maceradas.", "https://images.unsplash.com/photo-1551538827-9c037cb4f32a?w=500", true, "Mojito de Fresa", 140.00m, 0 },
                    { 30, 3, "Bebida gasificada servida en vaso con mucho hielo.", "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=500", true, "Refresco de Cola", 55.00m, 0 },
                    { 31, 3, "Jugo de limón Eureka fresco con jarabe simple y agua.", "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=500", true, "Limonada Natural", 60.00m, 0 },
                    { 32, 3, "Vodka premium con agua mineral carbonatada y limón.", "https://plus.unsplash.com/premium_photo-1668771899398-1cdd763f745e?w=500", true, "Vodka Tonic", 120.00m, 0 },
                    { 33, 3, "Agua mineral en vaso escarchado con sal y limón.", "https://images.unsplash.com/photo-1644929848364-cca2fbd64159?w=500", true, "Agua Mineral Preparada", 65.00m, 0 },
                    { 34, 3, "Trago de tequila reposado servido sobre hielo.", "https://images.unsplash.com/photo-1549746423-e5fe9cafded8?w=500", true, "Tequila en las Rocas", 150.00m, 0 },
                    { 35, 3, "Ron blanco, refresco de cola y un twist de limón.", "https://plus.unsplash.com/premium_photo-1664392087859-815b337c3324?w=500", true, "Cuba Libre", 110.00m, 0 },
                    { 36, 4, "Brownie de chocolate caliente recién horneado.", "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=500", true, "Brownie Clásico", 110.00m, 0 },
                    { 37, 4, "Brownie caliente coronado con helado de vainilla y salsa de caramelo.", "https://images.unsplash.com/photo-1551024506-0bccd828d307?w=500", true, "Brownie con Helado", 145.00m, 0 },
                    { 38, 4, "Tres bolas de nuestro helado premium de vainilla.", "https://images.unsplash.com/photo-1557142046-c704a3adf364?w=500", true, "Copa de Helado de Vainilla", 90.00m, 0 },
                    { 39, 4, "Fresas dulces rebanadas, bañadas en crema dulce y azúcar.", "https://images.unsplash.com/photo-1464305795204-6f5bbfc7fb81?w=500", true, "Fresas Frescas con Crema", 120.00m, 0 },
                    { 40, 4, "Fresas frescas asadas brevemente y bañadas en salsa de caramelo.", "https://images.unsplash.com/photo-1599034594900-f54069f84a97?w=500", true, "Fresas Caramelizadas", 135.00m, 0 },
                    { 41, 4, "Postre de chocolate con centro líquido, acompañado de helado.", "https://images.unsplash.com/photo-1624353365286-3f8d62daad51?w=500", true, "Volcán de Chocolate", 160.00m, 0 },
                    { 42, 4, "Helado de vainilla con trozos de brownie y abundante caramelo.", "https://images.unsplash.com/photo-1706251110069-c89b7dd5a36b?w=500", true, "Sundae Caramel", 130.00m, 0 },
                    { 43, 4, "Batido espeso de helado de vainilla y leche.", "https://plus.unsplash.com/premium_photo-1695868328902-b8a3b093da74?w=500", true, "Malteada de Vainilla", 115.00m, 0 },
                    { 44, 4, "Masa dulce horneada al momento con trozos de chocolate.", "https://images.unsplash.com/photo-1499636136210-6f4ee915583e?w=500", true, "Galleta Gigante en Sartén", 150.00m, 0 },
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
                column: "IngredientId",
                value: 26);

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
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 13, 0.10m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 12, 3, 0.50m });

            migrationBuilder.InsertData(
                table: "ModifierOptions",
                columns: new[] { "Id", "ModifierGroupId", "Name", "Price" },
                values: new object[,]
                {
                    { 14, 4, "Sabor Cola Regular", 0.00m },
                    { 15, 4, "Sabor Cola Light", 0.00m },
                    { 16, 4, "Sabor Limón", 0.00m },
                    { 17, 4, "Agua Mineral", 0.00m },
                    { 18, 5, "Pinta (473ml)", 0.00m },
                    { 19, 5, "Tarro Litro", 55.00m },
                    { 20, 5, "Jarra (2 Litros)", 140.00m },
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
                    { 8, 14, 3, 0.10m },
                    { 9, 17, 4, 0.35m },
                    { 10, 19, 4, 0.01m },
                    { 11, 17, 5, 0.35m },
                    { 12, 27, 5, 0.15m },
                    { 13, 4, 5, 0.05m },
                    { 14, 24, 6, 0.25m },
                    { 15, 6, 6, 0.05m },
                    { 16, 7, 6, 0.03m },
                    { 17, 31, 6, 0.02m },
                    { 18, 25, 6, 0.10m },
                    { 19, 22, 7, 0.25m },
                    { 20, 21, 7, 0.02m },
                    { 21, 33, 7, 0.03m },
                    { 22, 27, 8, 0.25m },
                    { 23, 32, 8, 3.00m },
                    { 24, 15, 9, 0.50m },
                    { 25, 14, 9, 0.08m },
                    { 26, 12, 10, 0.30m },
                    { 27, 17, 10, 0.20m },
                    { 28, 25, 10, 0.15m },
                    { 29, 27, 10, 0.10m },
                    { 30, 1, 11, 1.00m },
                    { 31, 2, 11, 1.00m },
                    { 32, 5, 11, 0.02m },
                    { 33, 6, 11, 0.03m },
                    { 34, 1, 12, 1.00m },
                    { 35, 2, 12, 1.00m },
                    { 36, 3, 12, 0.08m },
                    { 37, 4, 12, 0.06m },
                    { 38, 29, 13, 1.00m },
                    { 39, 19, 13, 0.01m },
                    { 40, 20, 13, 0.01m },
                    { 41, 15, 14, 1.00m },
                    { 42, 14, 14, 0.15m },
                    { 43, 8, 15, 1.00m },
                    { 44, 9, 15, 0.12m },
                    { 45, 10, 15, 0.20m },
                    { 46, 11, 15, 0.10m },
                    { 47, 8, 16, 1.00m },
                    { 48, 9, 16, 0.12m },
                    { 49, 10, 16, 0.20m },
                    { 50, 6, 16, 0.15m },
                    { 51, 8, 17, 1.00m },
                    { 52, 10, 17, 0.20m },
                    { 53, 11, 17, 0.08m },
                    { 54, 4, 17, 0.08m },
                    { 55, 16, 18, 0.25m },
                    { 56, 23, 18, 0.10m },
                    { 57, 34, 19, 0.20m },
                    { 58, 35, 19, 0.15m },
                    { 59, 36, 19, 0.05m },
                    { 60, 16, 19, 0.15m },
                    { 61, 30, 20, 0.22m },
                    { 62, 31, 20, 0.05m },
                    { 63, 33, 20, 0.02m },
                    { 64, 1, 21, 1.00m },
                    { 65, 16, 21, 0.18m },
                    { 66, 10, 21, 0.05m },
                    { 67, 29, 22, 0.50m },
                    { 68, 23, 22, 0.10m },
                    { 69, 32, 22, 4.00m },
                    { 70, 16, 23, 0.20m },
                    { 71, 23, 23, 0.10m },
                    { 72, 32, 23, 4.00m },
                    { 73, 32, 24, 3.00m },
                    { 74, 29, 24, 0.50m },
                    { 75, 24, 24, 0.10m },
                    { 76, 16, 25, 0.25m },
                    { 77, 21, 25, 0.03m },
                    { 78, 22, 25, 0.10m },
                    { 79, 43, 26, 0.35m },
                    { 80, 31, 26, 0.01m },
                    { 81, 44, 27, 0.35m },
                    { 82, 19, 27, 0.005m },
                    { 83, 45, 28, 0.06m },
                    { 84, 31, 28, 0.03m },
                    { 85, 48, 28, 0.02m },
                    { 86, 19, 28, 0.01m },
                    { 87, 47, 29, 0.06m },
                    { 88, 39, 29, 0.05m },
                    { 89, 48, 29, 0.02m },
                    { 90, 50, 29, 0.10m },
                    { 91, 49, 30, 0.05m },
                    { 92, 50, 30, 0.30m },
                    { 93, 31, 31, 0.06m },
                    { 94, 48, 31, 0.04m },
                    { 95, 50, 31, 0.25m },
                    { 96, 46, 32, 0.06m },
                    { 97, 50, 32, 0.20m },
                    { 98, 31, 32, 0.01m },
                    { 99, 50, 33, 0.35m },
                    { 100, 31, 33, 0.03m },
                    { 101, 19, 33, 0.01m },
                    { 102, 45, 34, 0.06m },
                    { 103, 31, 34, 0.01m },
                    { 104, 47, 35, 0.06m },
                    { 105, 49, 35, 0.05m },
                    { 106, 50, 35, 0.20m },
                    { 107, 31, 35, 0.01m },
                    { 108, 38, 36, 1.00m },
                    { 109, 41, 36, 0.01m },
                    { 110, 38, 37, 1.00m },
                    { 111, 37, 37, 0.10m },
                    { 112, 40, 37, 0.02m },
                    { 113, 37, 38, 0.25m },
                    { 114, 40, 38, 0.02m },
                    { 115, 39, 39, 0.15m },
                    { 116, 35, 39, 0.10m },
                    { 117, 41, 39, 0.02m },
                    { 118, 39, 40, 0.15m },
                    { 119, 40, 40, 0.05m },
                    { 120, 33, 40, 0.01m },
                    { 121, 42, 41, 0.05m },
                    { 122, 33, 41, 0.03m },
                    { 123, 37, 41, 0.10m },
                    { 124, 37, 42, 0.20m },
                    { 125, 38, 42, 0.50m },
                    { 126, 40, 42, 0.04m },
                    { 127, 37, 43, 0.20m },
                    { 128, 35, 43, 0.10m },
                    { 129, 42, 44, 0.10m },
                    { 130, 33, 44, 0.05m },
                    { 131, 41, 44, 0.03m },
                    { 132, 37, 45, 0.10m },
                    { 133, 49, 45, 0.05m },
                    { 134, 50, 45, 0.20m },
                    { 135, 5, 46, 0.15m },
                    { 136, 6, 46, 0.10m },
                    { 137, 7, 46, 0.05m },
                    { 138, 22, 46, 0.05m },
                    { 139, 32, 47, 3.00m },
                    { 140, 22, 47, 0.15m },
                    { 141, 23, 47, 0.05m },
                    { 142, 8, 48, 1.00m },
                    { 143, 9, 48, 0.15m },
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 15);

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
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 143);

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
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44);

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
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 50m, 10m, "Masa de Pizza", "Piezas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 15.5m, 5m, "Queso Mozzarella", "Kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 8.0m, 2m, "Pepperoni", "Kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 20.0m, 5m, "Carne de Res", "Kg" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 100m, 20m, "Pan de Hamburguesa", "Piezas" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CurrentStock", "MinimumStockAlert", "Name", "UnitOfMeasure" },
                values: new object[] { 5.0m, 1.5m, "Tocino", "Kg" });

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Término de la carne");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Quitar Ingredientes");

            migrationBuilder.UpdateData(
                table: "ModifierGroups",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Extras con costo");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Rojo");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Medio");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Bien cocido");

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 2, "Sin Cebolla" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 2, "Sin Tomate" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Price" },
                values: new object[] { "Sin Aderezo", 0m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Extra Queso", 15m });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ModifierGroupId", "Name" },
                values: new object[] { 3, "Extra Tocino" });

            migrationBuilder.UpdateData(
                table: "ModifierOptions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ModifierGroupId", "Name", "Price" },
                values: new object[] { 3, "Extra Carne", 40m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Clásica con extra queso", "", "Pizza Pepperoni", 250m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { 2, "Doble carne y tocino crujiente", "", "Hamburguesa con Tocino", 180m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[] { 3, "Lata 355ml", "", "Refresco de Cola", 45m, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[] { 3, "Botella 355ml", "", "Cerveza Artesanal", 85m, 60 });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 1, 1m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 2, 0.30m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 3,
                column: "IngredientId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 5, 2, 1m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 4, 0.25m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "IngredientId", "QuantityNeeded" },
                values: new object[] { 6, 0.05m });

            migrationBuilder.UpdateData(
                table: "RecipeDetails",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IngredientId", "ProductId", "QuantityNeeded" },
                values: new object[] { 2, 2, 0.05m });
        }
    }
}
