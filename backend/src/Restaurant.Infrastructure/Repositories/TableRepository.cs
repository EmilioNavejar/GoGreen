using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories
{
    public class TableRepository : ITableRepository
    {
        private readonly RestaurantDbContext _context;

        public TableRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<Table> AddAsync(Table table, int userId)
        {
            var isRegisterOpen = await _context.CashRegisters.AnyAsync(c => c.Status == "Open");
            if (!isRegisterOpen)
            {
                throw new Exception("No puedes abrir nuevas mesas porque no hay un turno de caja activo. Pide al gerente que abra la caja.");
            }

            bool exists = await _context.Tables
                .AnyAsync(t => t.Name.ToLower() == table.Name.ToLower() && t.IsActive);

            if (exists)
            {
                throw new Exception($"La mesa '{table.Name}' ya se encuentra activa en el mapa.");
            }

            table.UserId = userId;

            _context.Tables.Add(table);
            await _context.SaveChangesAsync();
            return table;
        }

       public async Task<bool> FreeTableAsync(int id)
        {
            var table = await _context.Tables.FirstOrDefaultAsync(t => t.Id == id);
            
            if(table == null)
            {
                return false; 
            }
            
            table.IsActive = false;
            table.CurrentGuests = 0;
            await _context.SaveChangesAsync();

            return true; 
        }

        public async Task<List<Table>> GetAllAsync(int userId, string userRole)
        {
            var query = _context.Tables.Where(t => t.IsActive);

            if (userRole == "Waiter")
            {
                query = query.Where(t => t.UserId == userId);
            }

            return await query.ToListAsync();
        }
    }
}