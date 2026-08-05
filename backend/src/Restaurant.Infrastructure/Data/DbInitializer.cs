using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection; 
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums; 
using System.Security.Cryptography;
using System.Text;

namespace Restaurant.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

            await context.Database.MigrateAsync();

            var adminExists = await context.Users.AnyAsync(u => u.Role == UserRole.Admin);

            if (!adminExists)
            {
                var defaultAdmin = new User
                {
                    Name = "Administrador",
                    LastName = "Principal",
                    PinHash = HashPin("123456"), 
                    Role = UserRole.Admin,
                    IsActive = true
                };

                context.Users.Add(defaultAdmin);
                await context.SaveChangesAsync();
            }
        }

        private static string HashPin(string pin)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}