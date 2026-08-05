using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories
{
    public class IngredientRepository : IIngredientRepository
    {
        private readonly RestaurantDbContext _context;

        public IngredientRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<List<Ingredient>> GetAllAsync()
        {
            return await _context.Ingredients
                                 .Where(i => i.IsActive)
                                 .OrderBy(i => i.Name)
                                 .ToListAsync();
        }

        public async Task<Ingredient?> GetByIdAsync(int id)
        {
            return await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == id && i.IsActive);
        }

        public async Task<Ingredient> CreateAsync(Ingredient ingredient)
        {
            _context.Ingredients.Add(ingredient);
            await _context.SaveChangesAsync();
            return ingredient;
        }

        public async Task<Ingredient?> UpdateAsync(int id, Ingredient ingredient)
        {
            var existingIngredient = await _context.Ingredients.FindAsync(id);
            if (existingIngredient == null) return null;

            existingIngredient.Name = ingredient.Name;
            existingIngredient.UnitOfMeasure = ingredient.UnitOfMeasure;
            existingIngredient.MinimumStockAlert = ingredient.MinimumStockAlert;

            await _context.SaveChangesAsync();
            return existingIngredient;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);
            if (ingredient == null) return false;

            ingredient.IsActive = false; 
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStockAsync(int id, decimal quantityToAdd)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);
            if (ingredient == null) return false;

            ingredient.CurrentStock += quantityToAdd;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}