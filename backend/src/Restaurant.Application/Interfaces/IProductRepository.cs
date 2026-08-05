using Restaurant.Domain.Entities;
namespace Restaurant.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync(bool includeInactive = false);
        Task<Product?> GetByIdAsync(int id, bool includeInactive = false);
        Task<Product> AddAsync(Product product,List<int> modifierGroupIds);
        Task UpdateAsync(Product product,List<int> modifierGroupIds);
        Task DeleteAsync(Product product);
        Task<List<RecipeDetail>> GetRecipeAsync(int productId);
        Task UpdateRecipeAsync(int productId, List<RecipeDetail> recipe);
    }
}