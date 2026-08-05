using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Infrastructure.Data
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<CashRegister> CashRegisters { get; set; }

        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<RecipeDetail> RecipeDetails { get; set; }
        public DbSet<ModifierGroup> ModifierGroups { get; set; }
        public DbSet<ModifierOption> ModifierOptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasQueryFilter(p => p.IsActive);

            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderDetails)
                .WithOne(d => d.Order)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade);




            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { Id = 1, Name = "Tortilla de Harina Grande", UnitOfMeasure = "pzas", CurrentStock = 100.0m, MinimumStockAlert = 20.0m, IsActive = true },
                new Ingredient { Id = 2, Name = "Frijoles Refritos", UnitOfMeasure = "kg", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 3, Name = "Queso Chihuahua", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 4, Name = "Queso Manchego", UnitOfMeasure = "kg", CurrentStock = 5.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 5, Name = "Queso Panela", UnitOfMeasure = "kg", CurrentStock = 4.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 6, Name = "Queso Parmesano", UnitOfMeasure = "kg", CurrentStock = 3.0m, MinimumStockAlert = 0.5m, IsActive = true },
                new Ingredient { Id = 7, Name = "Pan de Caja", UnitOfMeasure = "pzas", CurrentStock = 80.0m, MinimumStockAlert = 15.0m, IsActive = true },
                new Ingredient { Id = 8, Name = "Pan Bolillo", UnitOfMeasure = "pzas", CurrentStock = 50.0m, MinimumStockAlert = 10.0m, IsActive = true },
                new Ingredient { Id = 9, Name = "Croissant", UnitOfMeasure = "pzas", CurrentStock = 30.0m, MinimumStockAlert = 5.0m, IsActive = true },
                new Ingredient { Id = 10, Name = "Huevo Blanco", UnitOfMeasure = "pzas", CurrentStock = 360.0m, MinimumStockAlert = 60.0m, IsActive = true },
                new Ingredient { Id = 11, Name = "Masa para Hot Cakes", UnitOfMeasure = "litros", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 12, Name = "Avena Natural", UnitOfMeasure = "kg", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 13, Name = "Mayonesa", UnitOfMeasure = "kg", CurrentStock = 5.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 14, Name = "Aceite de Oliva", UnitOfMeasure = "litros", CurrentStock = 4.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 15, Name = "Aceite Vegetal", UnitOfMeasure = "litros", CurrentStock = 20.0m, MinimumStockAlert = 5.0m, IsActive = true },
                new Ingredient { Id = 16, Name = "Totopos de Maíz", UnitOfMeasure = "kg", CurrentStock = 12.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 17, Name = "Mantequilla", UnitOfMeasure = "kg", CurrentStock = 6.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 18, Name = "Mermelada de Fresa", UnitOfMeasure = "kg", CurrentStock = 5.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 19, Name = "Croutones", UnitOfMeasure = "kg", CurrentStock = 3.0m, MinimumStockAlert = 0.5m, IsActive = true },
                new Ingredient { Id = 20, Name = "Leche Entera", UnitOfMeasure = "litros", CurrentStock = 20.0m, MinimumStockAlert = 5.0m, IsActive = true },

                new Ingredient { Id = 21, Name = "Carne de Res Deshebrada", UnitOfMeasure = "kg", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 22, Name = "Jamón de Pavo", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 23, Name = "Tocino Ahumado", UnitOfMeasure = "kg", CurrentStock = 7.0m, MinimumStockAlert = 1.5m, IsActive = true },
                new Ingredient { Id = 24, Name = "Carne Seca (Machaca)", UnitOfMeasure = "kg", CurrentStock = 4.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 25, Name = "Salchicha", UnitOfMeasure = "kg", CurrentStock = 5.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 26, Name = "Pechuga de Pollo", UnitOfMeasure = "kg", CurrentStock = 12.0m, MinimumStockAlert = 3.0m, IsActive = true },

                new Ingredient { Id = 27, Name = "Tomate Huaje", UnitOfMeasure = "kg", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 28, Name = "Aguacate Hass", UnitOfMeasure = "kg", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 29, Name = "Lechuga Verde/Orejona", UnitOfMeasure = "pzas", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 30, Name = "Espinaca Fresca", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 31, Name = "Cebolla Blanca", UnitOfMeasure = "kg", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 32, Name = "Chile Verde (Serrano)", UnitOfMeasure = "kg", CurrentStock = 3.0m, MinimumStockAlert = 0.5m, IsActive = true },
                new Ingredient { Id = 33, Name = "Brócoli", UnitOfMeasure = "kg", CurrentStock = 4.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 34, Name = "Pimiento Morrón", UnitOfMeasure = "kg", CurrentStock = 5.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 35, Name = "Nopal Fresco", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 36, Name = "Pepino", UnitOfMeasure = "kg", CurrentStock = 12.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 37, Name = "Zanahoria", UnitOfMeasure = "kg", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 38, Name = "Betabel", UnitOfMeasure = "kg", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 39, Name = "Apio", UnitOfMeasure = "kg", CurrentStock = 6.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 40, Name = "Jícama", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 41, Name = "Naranja", UnitOfMeasure = "kg", CurrentStock = 30.0m, MinimumStockAlert = 8.0m, IsActive = true },
                new Ingredient { Id = 42, Name = "Papaya", UnitOfMeasure = "kg", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 43, Name = "Melón", UnitOfMeasure = "kg", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 44, Name = "Sandía", UnitOfMeasure = "kg", CurrentStock = 20.0m, MinimumStockAlert = 4.0m, IsActive = true },
                new Ingredient { Id = 45, Name = "Fresa Fresca", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 46, Name = "Mango", UnitOfMeasure = "kg", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 47, Name = "Guayaba", UnitOfMeasure = "kg", CurrentStock = 8.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 48, Name = "Toronja", UnitOfMeasure = "kg", CurrentStock = 15.0m, MinimumStockAlert = 3.0m, IsActive = true },
                new Ingredient { Id = 49, Name = "Aceitunas Negras", UnitOfMeasure = "kg", CurrentStock = 2.0m, MinimumStockAlert = 0.5m, IsActive = true },

                new Ingredient { Id = 50, Name = "Salsa Verde", UnitOfMeasure = "litros", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 51, Name = "Salsa Roja", UnitOfMeasure = "litros", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 52, Name = "Pan Dulce (Pieza)", UnitOfMeasure = "pzas", CurrentStock = 40.0m, MinimumStockAlert = 10.0m, IsActive = true },
                new Ingredient { Id = 53, Name = "Gelatina", UnitOfMeasure = "pzas", CurrentStock = 20.0m, MinimumStockAlert = 5.0m, IsActive = true },
                new Ingredient { Id = 54, Name = "Helado", UnitOfMeasure = "litros", CurrentStock = 10.0m, MinimumStockAlert = 2.0m, IsActive = true },
                new Ingredient { Id = 55, Name = "Bolsitas de Té", UnitOfMeasure = "pzas", CurrentStock = 100.0m, MinimumStockAlert = 20.0m, IsActive = true },
                new Ingredient { Id = 56, Name = "Café Molido", UnitOfMeasure = "kg", CurrentStock = 5.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 57, Name = "Polvo para Chocolate", UnitOfMeasure = "kg", CurrentStock = 4.0m, MinimumStockAlert = 1.0m, IsActive = true },
                new Ingredient { Id = 58, Name = "Agua Mineral", UnitOfMeasure = "litros", CurrentStock = 30.0m, MinimumStockAlert = 6.0m, IsActive = true }
            );

            modelBuilder.Entity<ModifierGroup>().HasData(
                new ModifierGroup { Id = 1, Name = "Proteína a Elección", Type = "radio" },
                new ModifierGroup { Id = 2, Name = "Pan a Elección", Type = "radio" },
                new ModifierGroup { Id = 3, Name = "Sabor de Té", Type = "radio" },
                new ModifierGroup { Id = 4, Name = "Tipo de Leche", Type = "radio" },
                new ModifierGroup { Id = 5, Name = "Extras (Opcionales)", Type = "checkbox" }
            );

            modelBuilder.Entity<ModifierOption>().HasData(
                new ModifierOption { Id = 1, Name = "Pollo", Price = 0.00m, ModifierGroupId = 1 },
                new ModifierOption { Id = 2, Name = "Res Deshebrada", Price = 0.00m, ModifierGroupId = 1 },
                new ModifierOption { Id = 3, Name = "Pastor", Price = 0.00m, ModifierGroupId = 1 },

                new ModifierOption { Id = 4, Name = "Pan Blanco", Price = 0.00m, ModifierGroupId = 2 },
                new ModifierOption { Id = 5, Name = "Pan Integral", Price = 0.00m, ModifierGroupId = 2 },
                new ModifierOption { Id = 6, Name = "Mantequilla", Price = 0.00m, ModifierGroupId = 2 },

                new ModifierOption { Id = 7, Name = "Manzanilla", Price = 0.00m, ModifierGroupId = 3 },
                new ModifierOption { Id = 8, Name = "Limón", Price = 0.00m, ModifierGroupId = 3 },
                new ModifierOption { Id = 9, Name = "Hierbabuena", Price = 0.00m, ModifierGroupId = 3 },

                new ModifierOption { Id = 10, Name = "Entera", Price = 0.00m, ModifierGroupId = 4 },
                new ModifierOption { Id = 11, Name = "Deslactosada", Price = 5.00m, ModifierGroupId = 4 },
                new ModifierOption { Id = 12, Name = "Almendra", Price = 10.00m, ModifierGroupId = 4 },

                new ModifierOption { Id = 13, Name = "Extra Tocino", Price = 25.00m, ModifierGroupId = 5 },
                new ModifierOption { Id = 14, Name = "Extra Aguacate", Price = 20.00m, ModifierGroupId = 5 },
                new ModifierOption { Id = 15, Name = "Huevo Estrellado Extra", Price = 15.00m, ModifierGroupId = 5 }
            );


            modelBuilder.Entity<Product>().HasData(
    new Product { Id = 1, Name = "Pan de Caja Tostado", Description = "Con mantequilla y mermelada.", Category = (ProductCategory)1, Price = 25.00m, ImageUrl = "https://images.unsplash.com/photo-1643473806845-485d1f11688c?w=500", Stock = 0, IsActive = true },
    new Product { Id = 2, Name = "Cuernito", Description = "Cuernito clásico.", Category = (ProductCategory)1, Price = 21.00m, ImageUrl = "https://images.unsplash.com/photo-1623334044303-241021148842?w=500", Stock = 0, IsActive = true },

    new Product { Id = 3, Name = "Burrito", Description = "Proteína a elección, tortilla de harina grande, frijoles, queso chihuahua y chile.", Category = (ProductCategory)2, Price = 120.00m, ImageUrl = "https://images.unsplash.com/photo-1626700051175-6818013e1d4f?w=500", Stock = 0, IsActive = true },
    new Product { Id = 4, Name = "Sándwich Jamón Queso", Description = "Sándwich de pan a elección, jamón y queso.", Category = (ProductCategory)2, Price = 62.00m, ImageUrl = "https://images.unsplash.com/photo-1528735602780-2552fd46c7af?w=500", Stock = 0, IsActive = true },
    new Product { Id = 5, Name = "Hot Cakes", Description = "Esponjosos y suaves preparados con la mezcla especial de la casa.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://plus.unsplash.com/premium_photo-1692193552660-233948b757a4?w=500", Stock = 0, IsActive = true },
    new Product { Id = 6, Name = "Sándwich Huevo Tocino", Description = "Sándwich de pan a elección, 2 huevos con tocino, mayonesa, tomate y aguacate.", Category = (ProductCategory)2, Price = 66.00m, ImageUrl = "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=500", Stock = 0, IsActive = true },
    new Product { Id = 7, Name = "Torta de Huevo Especial", Description = "2 Huevos, pan bolillo, mayonesa, tocino y jamón.", Category = (ProductCategory)2, Price = 120.00m, ImageUrl = "https://media.istockphoto.com/id/989446904/es/foto/casa-franc%C3%A9s-croque-madame-sandwich.webp?a=1&b=1&s=612x612&w=0&k=20&c=Rs3ku4fiq31qJjXTwR7fxC37m-ky9yVyNYykna3q1sI=", Stock = 0, IsActive = true },
    new Product { Id = 8, Name = "Croissant Jamón y Queso", Description = "Delicioso croissant, crujiente por fuera y suave por dentro, con jamón, queso manchego, tomate, lechuga y mayonesa.", Category = (ProductCategory)2, Price = 55.00m, ImageUrl = "https://plus.unsplash.com/premium_photo-1692913216152-790e80ddc9e8?w=500", Stock = 0, IsActive = true },
    new Product { Id = 9, Name = "Chilaquiles", Description = "Chilaquiles verdes o rojos.", Category = (ProductCategory)2, Price = 116.00m, ImageUrl = "https://images.unsplash.com/photo-1633372363856-f2fe2669a26e?w=500", Stock = 0, IsActive = true },
    new Product { Id = 10, Name = "Huevos y Omelettes Vegetarianos", Description = "2 Huevos, espinacas, brócoli y pimiento, ensalada verde.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://media.istockphoto.com/id/1411951184/es/foto/desayuno-cl%C3%A1sico-brit%C3%A1nico-con-tortilla-salchichas-tocino-ensalada-y-s%C3%A1ndwiches.webp?a=1&b=1&s=612x612&w=0&k=20&c=6wyZ2JvSxbr9hmU5ZDubYRhKf3N7dzeDVj3aWkwntE0=", Stock = 0, IsActive = true },
    new Product { Id = 12, Name = "Huevos Divorciados", Description = "2 Huevos, 2 tortillas con aceite, salsa verde, salsa roja y frijoles.", Category = (ProductCategory)2, Price = 112.00m, ImageUrl = "https://www.cocinavital.mx/wp-content/uploads/2017/09/huevos-divorciados-1.jpg", Stock = 0, IsActive = true },
    new Product { Id = 13, Name = "Huevos Revueltos", Description = "2 Huevos, frijoles, salsa y tortilla.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://images.unsplash.com/photo-1687630433648-294f1c78b070?w=500" },
    new Product { Id = 14, Name = "Huevos Rancheros", Description = "2 Huevos, 2 tortillas con aceite, salsa roja y frijoles.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://plus.unsplash.com/premium_photo-1722002815586-5eb05f11449c?w=500", Stock = 0, IsActive = true },
    new Product { Id = 15, Name = "Huevos Revueltos Mexicana", Description = "2 Huevos, frijoles, salsa y tortilla.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://media.istockphoto.com/id/1188984849/es/foto/huevos-revueltos-con-chaya.webp?a=1&b=1&s=612x612&w=0&k=20&c=eKfOwf2Zd1nbJutFjmFfEeCUnR1cRR-PPEMoL9wPnCM=", Stock = 0, IsActive = true },
    new Product { Id = 16, Name = "Huevos Estrellados", Description = "2 Huevos, frijoles, salsa y tortillas.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://images.unsplash.com/photo-1562918005-50afb98e5d32?w=500", Stock = 0, IsActive = true },
    new Product { Id = 17, Name = "Huevos Revueltos con Verdura", Description = "2 Huevos, cebolla, chile verde, tomate, frijoles y tortilla.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://plus.unsplash.com/premium_photo-1700179396194-a7b88a692a3a?w=500", Stock = 0, IsActive = true },
    new Product { Id = 18, Name = "Huevos Machacado", Description = "2 Huevos y carne seca, tortillas y salsa.", Category = (ProductCategory)2, Price = 116.00m, ImageUrl = "", Stock = 0, IsActive = true },
    new Product { Id = 19, Name = "Huevos Americanos", Description = "2 Huevos fritos o revueltos, 2 hot cakes, 2 tocinos o salchicha.", Category = (ProductCategory)2, Price = 120.00m, ImageUrl = "https://plus.unsplash.com/premium_photo-1748060691589-354299ff17ac?w=500", Stock = 0, IsActive = true },
    new Product { Id = 20, Name = "Migas Norteñas", Description = "2 Huevos, tortillas con aceite finamente cortadas, salsa y frijoles.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://cdn.avena.io/avena-recipes-v2/2019/10/1571782674187.jpeg", Stock = 0, IsActive = true },
    new Product { Id = 21, Name = "Ensalada César", Description = "Lechuga verde, orejona, tomate, pollo, queso parmesano, croutones.", Category = (ProductCategory)2, Price = 106.00m, ImageUrl = "https://images.unsplash.com/photo-1607532941433-304659e8198a?w=500", Stock = 0, IsActive = true },

    new Product { Id = 22, Name = "Jugo Cactuos", Description = "Jugo de nopal, naranja, papaya, pepino. (Cal 117.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=500", Stock = 0, IsActive = true },
    new Product { Id = 23, Name = "Jugo Green", Description = "Jugo de melón, pepino, espinaca. (Cal 71)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.unsplash.com/photo-1556881286-fc6915169721?w=500", Stock = 0, IsActive = true },
    new Product { Id = 24, Name = "Jugo Hasta la Vista", Description = "Jugo de betabel, zanahoria, fresa, apio. (Cal 117.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 25, Name = "Jugo Hidratante", Description = "Jugo de sandía, pepino, nopal, espinaca. (Cal 70.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 26, Name = "Jugo Antiox", Description = "Jugo de naranja, papaya, espinaca. (Cal 96.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 27, Name = "Jugo Tropical", Description = "Jugo de mango, zanahoria, pepino, apio. (Cal 96.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 28, Name = "Jugo Resfriado", Description = "Jugo de guayaba, pepino, espinaca, betabel. (Cal 96.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 29, Name = "Jugo Corazón", Description = "Jugo de melón, espinaca y apio. (Cal 56.5)", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 30, Name = "Jugo Defensa", Description = "Jugo de toronja, nopal, pepino, espinaca, zanahoria.", Category = (ProductCategory)3, Price = 52.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_drinks_otra_jugo_combinado_n.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 31, Name = "Jugo Naranja Papaya", Description = "Jugo de naranja y papaya.", Category = (ProductCategory)3, Price = 43.00m, ImageUrl = "https://images.unsplash.com/photo-1621506289937-a8e4df240d0b?w=500", Stock = 0, IsActive = true },
    new Product { Id = 32, Name = "Jugo de Toronja", Description = "Jugo de toronja fresco.", Category = (ProductCategory)3, Price = 43.00m, ImageUrl = "https://images.unsplash.com/photo-1574558872288-51000632a93c?w=500", Stock = 0, IsActive = true },
    new Product { Id = 33, Name = "Té", Description = "Té de sabor a elección.", Category = (ProductCategory)3, Price = 20.00m, ImageUrl = "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=500", Stock = 0, IsActive = true },
    new Product { Id = 34, Name = "Café Americano", Description = "Café americano.", Category = (ProductCategory)3, Price = 16.00m, ImageUrl = "https://images.unsplash.com/photo-1497935586351-b67a49e012bf?w=500", Stock = 0, IsActive = true },
    new Product { Id = 35, Name = "Chocolate Caliente", Description = "Chocolate.", Category = (ProductCategory)3, Price = 35.00m, ImageUrl = "https://images.unsplash.com/photo-1542990253-0d0f5be5f0ed?w=500", Stock = 0, IsActive = true },
    new Product { Id = 36, Name = "Chocolate Frío (Chocomilk)", Description = "Chocolate.", Category = (ProductCategory)3, Price = 35.00m, ImageUrl = "https://media.istockphoto.com/id/821034724/es/foto/fr%C3%ADo-refrescante-helado-de-leche-con-chocolate-caliente.webp?a=1&b=1&s=612x612&w=0&k=20&c=AngTxcmqHt7SGkhVJ1aYaKmgvtvDIQbYcTJUmTrKXmo=", Stock = 0, IsActive = true },
    new Product { Id = 37, Name = "Vaso de Leche", Description = "Leche a elección.", Category = (ProductCategory)3, Price = 24.00m, ImageUrl = "https://images.unsplash.com/photo-1563636619-e9143da7973b?w=500", Stock = 0, IsActive = true },
    new Product { Id = 38, Name = "Agua Mineral", Description = "Agua mineral.", Category = (ProductCategory)3, Price = 27.00m, ImageUrl = "https://images.unsplash.com/photo-1638688569176-5b6db19f9d2a?w=500", Stock = 0, IsActive = true },

    new Product { Id = 39, Name = "Pan Dulce", Description = "Selección del día.", Category = (ProductCategory)4, Price = 21.00m, ImageUrl = "https://images.rappi.com.mx/products/gp_pastry_otra_pan_dulce.jpg?d=300x300&e=webp&q=10", Stock = 0, IsActive = true },
    new Product { Id = 40, Name = "Gelatina", Description = "Deliciosa gelatina.", Category = (ProductCategory)4, Price = 21.00m, ImageUrl = "https://images.unsplash.com/photo-1597384462874-56b0bdeca197?w=500", Stock = 0, IsActive = true },
    new Product { Id = 41, Name = "Helado", Description = "Una gran variedad de helados.", Category = (ProductCategory)4, Price = 26.00m, ImageUrl = "https://images.unsplash.com/photo-1557142046-c704a3adf364?w=500", Stock = 0, IsActive = true },

    new Product { Id = 42, Name = "Avena", Description = "Avena con fruta.", Category = (ProductCategory)5, Price = 89.00m, ImageUrl = "https://images.unsplash.com/photo-1510776478953-fa4dc5de04ca?w=500", Stock = 0, IsActive = true },
    new Product { Id = 43, Name = "Ensalada Griega", Description = "Mix de lechugas, tomate, pepino, aceitunas negras, aceite de oliva, limón, sal y pimienta.", Category = (ProductCategory)5, Price = 106.00m, ImageUrl = "https://images.unsplash.com/photo-1540189549336-e6e99c3679fe?w=500", Stock = 0, IsActive = true },
    new Product { Id = 44, Name = "Fruta o Verdura Rayada", Description = "Jícama, pepino y betabel rayada.", Category = (ProductCategory)5, Price = 35.00m, ImageUrl = "https://images.unsplash.com/photo-1610832958506-aa56368176cf?w=500", Stock = 0, IsActive = true }
);

            modelBuilder.Entity<RecipeDetail>().HasData(
                // 1. Pan de Caja Tostado (Pan, Mantequilla, Mermelada)
                new RecipeDetail { Id = 1, ProductId = 1, IngredientId = 7, QuantityNeeded = 2.00m }, // 2 Rebanadas de pan
                new RecipeDetail { Id = 2, ProductId = 1, IngredientId = 17, QuantityNeeded = 0.02m }, // 20g Mantequilla
                new RecipeDetail { Id = 3, ProductId = 1, IngredientId = 18, QuantityNeeded = 0.03m }, // 30g Mermelada

                // 2. Cuernito
                new RecipeDetail { Id = 4, ProductId = 2, IngredientId = 9, QuantityNeeded = 1.00m }, // 1 Cuernito
                new RecipeDetail { Id = 5, ProductId = 2, IngredientId = 17, QuantityNeeded = 0.01m }, // 10g Mantequilla base

                // 3. Burrito (Tortilla, Frijoles, Queso, Chile, Base Res)
                new RecipeDetail { Id = 6, ProductId = 3, IngredientId = 1, QuantityNeeded = 1.00m }, // 1 Tortilla
                new RecipeDetail { Id = 7, ProductId = 3, IngredientId = 2, QuantityNeeded = 0.08m }, // 80g Frijoles
                new RecipeDetail { Id = 8, ProductId = 3, IngredientId = 3, QuantityNeeded = 0.05m }, // 50g Chihuahua
                new RecipeDetail { Id = 9, ProductId = 3, IngredientId = 32, QuantityNeeded = 0.01m }, // 10g Chile Verde
                new RecipeDetail { Id = 10, ProductId = 3, IngredientId = 21, QuantityNeeded = 0.10m }, // 100g Res (Base sugerida)

                // 4. Sándwich Jamón Queso
                new RecipeDetail { Id = 11, ProductId = 4, IngredientId = 7, QuantityNeeded = 2.00m }, // 2 Panes
                new RecipeDetail { Id = 12, ProductId = 4, IngredientId = 22, QuantityNeeded = 0.05m }, // 50g Jamón
                new RecipeDetail { Id = 13, ProductId = 4, IngredientId = 4, QuantityNeeded = 0.04m }, // 40g Manchego
                new RecipeDetail { Id = 14, ProductId = 4, IngredientId = 13, QuantityNeeded = 0.02m }, // 20g Mayonesa

                // 5. Hot Cakes
                new RecipeDetail { Id = 15, ProductId = 5, IngredientId = 11, QuantityNeeded = 0.25m }, // 250ml Masa
                new RecipeDetail { Id = 16, ProductId = 5, IngredientId = 17, QuantityNeeded = 0.02m }, // 20g Mantequilla

                // 6. Sándwich Huevo Tocino
                new RecipeDetail { Id = 17, ProductId = 6, IngredientId = 7, QuantityNeeded = 2.00m }, // 2 Panes
                new RecipeDetail { Id = 18, ProductId = 6, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 19, ProductId = 6, IngredientId = 23, QuantityNeeded = 0.04m }, // 40g Tocino
                new RecipeDetail { Id = 20, ProductId = 6, IngredientId = 28, QuantityNeeded = 0.04m }, // 40g Aguacate

                // 7. Torta de Huevo Especial
                new RecipeDetail { Id = 21, ProductId = 7, IngredientId = 8, QuantityNeeded = 1.00m }, // 1 Bolillo
                new RecipeDetail { Id = 22, ProductId = 7, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 23, ProductId = 7, IngredientId = 23, QuantityNeeded = 0.03m }, // 30g Tocino
                new RecipeDetail { Id = 24, ProductId = 7, IngredientId = 22, QuantityNeeded = 0.03m }, // 30g Jamón
                new RecipeDetail { Id = 25, ProductId = 7, IngredientId = 13, QuantityNeeded = 0.02m }, // 20g Mayonesa

                // 8. Croissant Jamón y Queso
                new RecipeDetail { Id = 26, ProductId = 8, IngredientId = 9, QuantityNeeded = 1.00m }, // 1 Croissant
                new RecipeDetail { Id = 27, ProductId = 8, IngredientId = 22, QuantityNeeded = 0.05m }, // 50g Jamón
                new RecipeDetail { Id = 28, ProductId = 8, IngredientId = 4, QuantityNeeded = 0.04m }, // 40g Manchego
                new RecipeDetail { Id = 29, ProductId = 8, IngredientId = 29, QuantityNeeded = 0.02m }, // 20g Lechuga
                new RecipeDetail { Id = 30, ProductId = 8, IngredientId = 27, QuantityNeeded = 0.03m }, // 30g Tomate

                // 9. Chilaquiles
                new RecipeDetail { Id = 31, ProductId = 9, IngredientId = 16, QuantityNeeded = 0.15m }, // 150g Totopos
                new RecipeDetail { Id = 32, ProductId = 9, IngredientId = 50, QuantityNeeded = 0.10m }, // 100ml Salsa Verde/Roja
                new RecipeDetail { Id = 33, ProductId = 9, IngredientId = 5, QuantityNeeded = 0.03m }, // 30g Queso Panela
                new RecipeDetail { Id = 34, ProductId = 9, IngredientId = 31, QuantityNeeded = 0.02m }, // 20g Cebolla

                // 10. Huevos Vegetarianos
                new RecipeDetail { Id = 35, ProductId = 10, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 36, ProductId = 10, IngredientId = 30, QuantityNeeded = 0.03m }, // 30g Espinaca
                new RecipeDetail { Id = 37, ProductId = 10, IngredientId = 33, QuantityNeeded = 0.05m }, // 50g Brócoli
                new RecipeDetail { Id = 38, ProductId = 10, IngredientId = 34, QuantityNeeded = 0.03m }, // 30g Pimiento

                // 11. Huevos Light
                new RecipeDetail { Id = 39, ProductId = 11, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 40, ProductId = 11, IngredientId = 30, QuantityNeeded = 0.04m }, // 40g Espinaca
                new RecipeDetail { Id = 41, ProductId = 11, IngredientId = 5, QuantityNeeded = 0.04m }, // 40g Panela
                new RecipeDetail { Id = 42, ProductId = 11, IngredientId = 2, QuantityNeeded = 0.05m }, // 50g Frijoles

                // 12. Huevos Divorciados
                new RecipeDetail { Id = 43, ProductId = 12, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 44, ProductId = 12, IngredientId = 50, QuantityNeeded = 0.05m }, // 50ml Verde
                new RecipeDetail { Id = 45, ProductId = 12, IngredientId = 51, QuantityNeeded = 0.05m }, // 50ml Roja
                new RecipeDetail { Id = 46, ProductId = 12, IngredientId = 2, QuantityNeeded = 0.08m }, // 80g Frijol

                // 13. Huevos Revueltos
                new RecipeDetail { Id = 47, ProductId = 13, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 48, ProductId = 13, IngredientId = 2, QuantityNeeded = 0.08m }, // 80g Frijol
                new RecipeDetail { Id = 49, ProductId = 13, IngredientId = 51, QuantityNeeded = 0.03m }, // 30ml Salsa

                // 14. Huevos Rancheros
                new RecipeDetail { Id = 50, ProductId = 14, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 51, ProductId = 14, IngredientId = 16, QuantityNeeded = 0.05m }, // Base Tortilla/Totopo
                new RecipeDetail { Id = 52, ProductId = 14, IngredientId = 51, QuantityNeeded = 0.08m }, // 80ml Salsa Roja
                new RecipeDetail { Id = 53, ProductId = 14, IngredientId = 2, QuantityNeeded = 0.08m }, // 80g Frijoles

                // 15. Huevos Revueltos Mexicana
                new RecipeDetail { Id = 54, ProductId = 15, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 55, ProductId = 15, IngredientId = 27, QuantityNeeded = 0.03m }, // 30g Tomate
                new RecipeDetail { Id = 56, ProductId = 15, IngredientId = 31, QuantityNeeded = 0.02m }, // 20g Cebolla
                new RecipeDetail { Id = 57, ProductId = 15, IngredientId = 32, QuantityNeeded = 0.01m }, // 10g Chile Verde

                // 16. Huevos Estrellados
                new RecipeDetail { Id = 58, ProductId = 16, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 59, ProductId = 16, IngredientId = 2, QuantityNeeded = 0.08m }, // 80g Frijol
                new RecipeDetail { Id = 60, ProductId = 16, IngredientId = 15, QuantityNeeded = 0.01m }, // 10ml Aceite

                // 17. Huevos Revueltos con Verdura
                new RecipeDetail { Id = 61, ProductId = 17, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 62, ProductId = 17, IngredientId = 31, QuantityNeeded = 0.03m }, // 30g Cebolla
                new RecipeDetail { Id = 63, ProductId = 17, IngredientId = 27, QuantityNeeded = 0.04m }, // 40g Tomate
                new RecipeDetail { Id = 64, ProductId = 17, IngredientId = 32, QuantityNeeded = 0.01m }, // 10g Chile

                // 18. Huevos Machacado
                new RecipeDetail { Id = 65, ProductId = 18, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 66, ProductId = 18, IngredientId = 24, QuantityNeeded = 0.05m }, // 50g Machaca
                new RecipeDetail { Id = 67, ProductId = 18, IngredientId = 51, QuantityNeeded = 0.05m }, // 50ml Salsa

                // 19. Huevos Americanos
                new RecipeDetail { Id = 68, ProductId = 19, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 69, ProductId = 19, IngredientId = 11, QuantityNeeded = 0.15m }, // 150ml Masa
                new RecipeDetail { Id = 70, ProductId = 19, IngredientId = 23, QuantityNeeded = 0.04m }, // 40g Tocino

                // 20. Migas Norteñas
                new RecipeDetail { Id = 71, ProductId = 20, IngredientId = 10, QuantityNeeded = 2.00m }, // 2 Huevos
                new RecipeDetail { Id = 72, ProductId = 20, IngredientId = 16, QuantityNeeded = 0.06m }, // 60g Tortilla
                new RecipeDetail { Id = 73, ProductId = 20, IngredientId = 51, QuantityNeeded = 0.04m }, // 40ml Salsa

                // 21. Ensalada César
                new RecipeDetail { Id = 74, ProductId = 21, IngredientId = 29, QuantityNeeded = 0.15m }, // 150g Lechuga
                new RecipeDetail { Id = 75, ProductId = 21, IngredientId = 26, QuantityNeeded = 0.10m }, // 100g Pollo
                new RecipeDetail { Id = 76, ProductId = 21, IngredientId = 6, QuantityNeeded = 0.02m }, // 20g Parmesano
                new RecipeDetail { Id = 77, ProductId = 21, IngredientId = 19, QuantityNeeded = 0.03m }, // 30g Croutones

                // 22. Jugo Cactuos (Nopal, Naranja, Papaya, Pepino)
                new RecipeDetail { Id = 78, ProductId = 22, IngredientId = 35, QuantityNeeded = 0.05m }, // 50g Nopal
                new RecipeDetail { Id = 79, ProductId = 22, IngredientId = 41, QuantityNeeded = 0.15m }, // 150g Naranja
                new RecipeDetail { Id = 80, ProductId = 22, IngredientId = 42, QuantityNeeded = 0.05m }, // 50g Papaya
                new RecipeDetail { Id = 81, ProductId = 22, IngredientId = 36, QuantityNeeded = 0.05m }, // 50g Pepino

                // 23. Jugo Green (Melon, Pepino, Espinaca)
                new RecipeDetail { Id = 82, ProductId = 23, IngredientId = 43, QuantityNeeded = 0.10m }, // 100g Melón
                new RecipeDetail { Id = 83, ProductId = 23, IngredientId = 36, QuantityNeeded = 0.10m }, // 100g Pepino
                new RecipeDetail { Id = 84, ProductId = 23, IngredientId = 30, QuantityNeeded = 0.05m }, // 50g Espinaca

                // 24. Jugo Hasta la Vista (Betabel, Zanahoria, Fresa, Apio)
                new RecipeDetail { Id = 85, ProductId = 24, IngredientId = 38, QuantityNeeded = 0.10m }, // 100g Betabel
                new RecipeDetail { Id = 86, ProductId = 24, IngredientId = 37, QuantityNeeded = 0.10m }, // 100g Zanahoria
                new RecipeDetail { Id = 87, ProductId = 24, IngredientId = 45, QuantityNeeded = 0.05m }, // 50g Fresa
                new RecipeDetail { Id = 88, ProductId = 24, IngredientId = 39, QuantityNeeded = 0.03m }, // 30g Apio

                // 25. Jugo Hidratante (Sandia, Pepino, Nopal, Espinaca)
                new RecipeDetail { Id = 89, ProductId = 25, IngredientId = 44, QuantityNeeded = 0.15m }, // 150g Sandía
                new RecipeDetail { Id = 90, ProductId = 25, IngredientId = 36, QuantityNeeded = 0.05m }, // 50g Pepino
                new RecipeDetail { Id = 91, ProductId = 25, IngredientId = 35, QuantityNeeded = 0.03m }, // 30g Nopal
                new RecipeDetail { Id = 92, ProductId = 25, IngredientId = 30, QuantityNeeded = 0.03m }, // 30g Espinaca

                // 26. Jugo Antiox (Naranja, Papaya, Espinaca)
                new RecipeDetail { Id = 93, ProductId = 26, IngredientId = 41, QuantityNeeded = 0.15m }, // 150g Naranja
                new RecipeDetail { Id = 94, ProductId = 26, IngredientId = 42, QuantityNeeded = 0.08m }, // 80g Papaya
                new RecipeDetail { Id = 95, ProductId = 26, IngredientId = 30, QuantityNeeded = 0.05m }, // 50g Espinaca

                // 27. Jugo Tropical (Mango, Zanahoria, Pepino, Apio)
                new RecipeDetail { Id = 96, ProductId = 27, IngredientId = 46, QuantityNeeded = 0.10m }, // 100g Mango
                new RecipeDetail { Id = 97, ProductId = 27, IngredientId = 37, QuantityNeeded = 0.10m }, // 100g Zanahoria
                new RecipeDetail { Id = 98, ProductId = 27, IngredientId = 36, QuantityNeeded = 0.05m }, // 50g Pepino
                new RecipeDetail { Id = 99, ProductId = 27, IngredientId = 39, QuantityNeeded = 0.03m }, // 30g Apio

                // 28. Jugo Resfriado (Guayaba, Pepino, Espinaca, Betabel)
                new RecipeDetail { Id = 100, ProductId = 28, IngredientId = 47, QuantityNeeded = 0.10m }, // 100g Guayaba
                new RecipeDetail { Id = 101, ProductId = 28, IngredientId = 36, QuantityNeeded = 0.08m }, // 80g Pepino
                new RecipeDetail { Id = 102, ProductId = 28, IngredientId = 30, QuantityNeeded = 0.05m }, // 50g Espinaca
                new RecipeDetail { Id = 103, ProductId = 28, IngredientId = 38, QuantityNeeded = 0.05m }, // 50g Betabel

                // 29. Jugo Corazón (Melon, Espinaca, Apio)
                new RecipeDetail { Id = 104, ProductId = 29, IngredientId = 43, QuantityNeeded = 0.15m }, // 150g Melón
                new RecipeDetail { Id = 105, ProductId = 29, IngredientId = 30, QuantityNeeded = 0.08m }, // 80g Espinaca
                new RecipeDetail { Id = 106, ProductId = 29, IngredientId = 39, QuantityNeeded = 0.05m }, // 50g Apio

                // 30. Jugo Defensa (Toronja, Nopal, Pepino, Espinaca, Zanahoria)
                new RecipeDetail { Id = 107, ProductId = 30, IngredientId = 48, QuantityNeeded = 0.10m }, // 100g Toronja
                new RecipeDetail { Id = 108, ProductId = 30, IngredientId = 35, QuantityNeeded = 0.05m }, // 50g Nopal
                new RecipeDetail { Id = 109, ProductId = 30, IngredientId = 36, QuantityNeeded = 0.05m }, // 50g Pepino
                new RecipeDetail { Id = 110, ProductId = 30, IngredientId = 30, QuantityNeeded = 0.03m }, // 30g Espinaca
                new RecipeDetail { Id = 111, ProductId = 30, IngredientId = 37, QuantityNeeded = 0.05m }, // 50g Zanahoria

                // 31. Jugo Naranja Papaya
                new RecipeDetail { Id = 112, ProductId = 31, IngredientId = 41, QuantityNeeded = 0.20m }, // 200g Naranja
                new RecipeDetail { Id = 113, ProductId = 31, IngredientId = 42, QuantityNeeded = 0.10m }, // 100g Papaya

                // 32. Toronja
                new RecipeDetail { Id = 114, ProductId = 32, IngredientId = 48, QuantityNeeded = 0.30m }, // 300g Toronja
                new RecipeDetail { Id = 115, ProductId = 32, IngredientId = 58, QuantityNeeded = 0.02m }, // Chorro Agua si aplica

                // 33. Té
                new RecipeDetail { Id = 116, ProductId = 33, IngredientId = 55, QuantityNeeded = 1.00m }, // 1 Bolsa Té
                new RecipeDetail { Id = 117, ProductId = 33, IngredientId = 58, QuantityNeeded = 0.25m }, // 250ml Agua

                // 34. Café Americano
                new RecipeDetail { Id = 118, ProductId = 34, IngredientId = 56, QuantityNeeded = 0.02m }, // 20g Café
                new RecipeDetail { Id = 119, ProductId = 34, IngredientId = 58, QuantityNeeded = 0.25m }, // 250ml Agua

                // 35. Chocolate Caliente
                new RecipeDetail { Id = 120, ProductId = 35, IngredientId = 57, QuantityNeeded = 0.03m }, // 30g Polvo
                new RecipeDetail { Id = 121, ProductId = 35, IngredientId = 20, QuantityNeeded = 0.25m }, // 250ml Leche

                // 36. Chocolate Frío
                new RecipeDetail { Id = 122, ProductId = 36, IngredientId = 57, QuantityNeeded = 0.03m }, // 30g Polvo
                new RecipeDetail { Id = 123, ProductId = 36, IngredientId = 20, QuantityNeeded = 0.25m }, // 250ml Leche

                // 37. Vaso de Leche
                new RecipeDetail { Id = 124, ProductId = 37, IngredientId = 20, QuantityNeeded = 0.30m }, // 300ml Leche
                new RecipeDetail { Id = 125, ProductId = 37, IngredientId = 57, QuantityNeeded = 0.00m }, // Filler para 2 items

                // 38. Agua Mineral
                new RecipeDetail { Id = 126, ProductId = 38, IngredientId = 58, QuantityNeeded = 0.35m }, // 350ml Agua Mineral
                new RecipeDetail { Id = 127, ProductId = 38, IngredientId = 36, QuantityNeeded = 0.01m }, // Filler (rodaja pepino/limon)

                // --- DESSERT (Products 39 - 41) ---
                // 39. Pan Dulce
                new RecipeDetail { Id = 128, ProductId = 39, IngredientId = 52, QuantityNeeded = 1.00m }, // 1 Pieza
                new RecipeDetail { Id = 129, ProductId = 39, IngredientId = 17, QuantityNeeded = 0.01m }, // Untada Mantequilla

                // 40. Gelatina
                new RecipeDetail { Id = 130, ProductId = 40, IngredientId = 53, QuantityNeeded = 1.00m }, // 1 Gelatina
                new RecipeDetail { Id = 131, ProductId = 40, IngredientId = 20, QuantityNeeded = 0.02m }, // 20ml Leche/Crema si aplica

                // 41. Helado
                new RecipeDetail { Id = 132, ProductId = 41, IngredientId = 54, QuantityNeeded = 0.15m }, // 150ml Helado
                new RecipeDetail { Id = 133, ProductId = 41, IngredientId = 45, QuantityNeeded = 0.02m }, // Fresa adorno

                // 42. Avena
                new RecipeDetail { Id = 134, ProductId = 42, IngredientId = 12, QuantityNeeded = 0.10m }, // 100g Avena
                new RecipeDetail { Id = 135, ProductId = 42, IngredientId = 45, QuantityNeeded = 0.05m }, // 50g Fresa/Fruta

                // 43. Ensalada Griega
                new RecipeDetail { Id = 136, ProductId = 43, IngredientId = 29, QuantityNeeded = 0.10m }, // 100g Lechuga
                new RecipeDetail { Id = 137, ProductId = 43, IngredientId = 36, QuantityNeeded = 0.05m }, // 50g Pepino
                new RecipeDetail { Id = 138, ProductId = 43, IngredientId = 27, QuantityNeeded = 0.05m }, // 50g Tomate
                new RecipeDetail { Id = 139, ProductId = 43, IngredientId = 49, QuantityNeeded = 0.03m }, // 30g Aceitunas
                new RecipeDetail { Id = 140, ProductId = 43, IngredientId = 14, QuantityNeeded = 0.02m }, // 20ml Aceite Oliva

                // 44. Fruta O Verdura Rayada
                new RecipeDetail { Id = 141, ProductId = 44, IngredientId = 40, QuantityNeeded = 0.10m }, // 100g Jícama
                new RecipeDetail { Id = 142, ProductId = 44, IngredientId = 36, QuantityNeeded = 0.10m }, // 100g Pepino
                new RecipeDetail { Id = 143, ProductId = 44, IngredientId = 38, QuantityNeeded = 0.10m }  // 100g Betabel
            );


        }
    }
}
