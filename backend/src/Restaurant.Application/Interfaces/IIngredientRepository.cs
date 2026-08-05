using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces
{
    public interface IIngredientRepository
    {
        Task<List<Ingredient>> GetAllAsync();
        Task<Ingredient?> GetByIdAsync(int id);
        Task<Ingredient> CreateAsync(Ingredient ingredient);
        Task<Ingredient?> UpdateAsync(int id, Ingredient ingredient);
        Task<bool> DeleteAsync(int id);
        
        Task<bool> UpdateStockAsync(int id, decimal quantityToAdd);
    }
}