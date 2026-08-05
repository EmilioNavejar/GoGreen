using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories
{
    public class ModifierRepository : IModifierRepository
    {
        private readonly RestaurantDbContext _context;


        public ModifierRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<List<ModifierGroup>> GetAllGroupsAsync()
        {
            return await _context.ModifierGroups.Include(g => g.Options).ToListAsync();
        }

        public async Task<ModifierGroup> CreateGroupAsync(ModifierGroup group)
        {
            _context.ModifierGroups.Add(group);
            await _context.SaveChangesAsync();
            return group;
        }

        public async Task<ModifierGroup> UpdateGroupAsync(ModifierGroup group)
        {
            var existing = await _context.ModifierGroups
                .Include(g => g.Options)
                .FirstOrDefaultAsync(g => g.Id == group.Id);

            if (existing == null) throw new Exception("Grupo no encontrado");

            existing.Name = group.Name;
            existing.Type = group.Type;

            var incomingOptionIds = group.Options.Select(o => o.Id).ToList();
            var toRemove = existing.Options.Where(o => !incomingOptionIds.Contains(o.Id)).ToList();
            foreach (var opt in toRemove) _context.ModifierOptions.Remove(opt);

            foreach (var opt in group.Options)
            {
                if (opt.Id == 0) 
                {
                    existing.Options.Add(opt);
                }
                else 
                {
                    var existingOpt = existing.Options.FirstOrDefault(o => o.Id == opt.Id);
                    if (existingOpt != null)
                    {
                        existingOpt.Name = opt.Name;
                        existingOpt.Price = opt.Price;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteGroupAsync(int id)
        {
            var group = await _context.ModifierGroups.FindAsync(id);
            if (group != null)
            {
                _context.ModifierGroups.Remove(group);
                await _context.SaveChangesAsync();
            }
        }
    }
}