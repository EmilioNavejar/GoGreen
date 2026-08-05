using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly RestaurantDbContext _context;

        public ProductRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<Product> AddAsync(Product product, List<int> modifierGroupIds)
        {
            if (modifierGroupIds != null && modifierGroupIds.Any())
            {
                var groups = await _context.ModifierGroups
                                           .Where(g => modifierGroupIds.Contains(g.Id))
                                           .ToListAsync();
                product.ModifierGroups = groups; 
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task DeleteAsync(Product product)
        {
            product.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<Product>> GetAllAsync(bool includeInactive = false)
        {
            var query = _context.Products
                                .Include(p => p.Recipe)
                                    .ThenInclude(r => r.Ingredient)
                                .Include(p => p.ModifierGroups)
                                    .ThenInclude(mg => mg.Options)
                                .AsQueryable();

            if (includeInactive)
            {
                query = query.IgnoreQueryFilters();
            }
            else
            {
                query = query.Where(p => p.IsActive);
            }

            return await query.OrderBy(p => p.Name).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id, bool includeInactive = false)
        {
            if (includeInactive)
            {
                return await _context.Products.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
            }

            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<List<RecipeDetail>> GetRecipeAsync(int productId)
        {
            return await _context.RecipeDetails
                                             .Include(r => r.Ingredient)
                                             .Where(r => r.ProductId == productId)
                                             .ToListAsync();
        }

        public async Task UpdateAsync(Product product, List<int> modifierGroupIds)
        {
            var existingProduct = await _context.Products
                .Include(p => p.ModifierGroups)
                .FirstOrDefaultAsync(p => p.Id == product.Id);

            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Category = product.Category;
                existingProduct.Stock = product.Stock;
                existingProduct.ImageUrl = product.ImageUrl;
                existingProduct.IsActive = product.IsActive;

                existingProduct.ModifierGroups.Clear();

                if (modifierGroupIds != null && modifierGroupIds.Any())
                {
                    var newGroups = await _context.ModifierGroups
                                                  .Where(g => modifierGroupIds.Contains(g.Id))
                                                  .ToListAsync();
                    
                    foreach (var group in newGroups)
                    {
                        existingProduct.ModifierGroups.Add(group);
                    }
                }

                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateRecipeAsync(int productId, List<RecipeDetail> newRecipe)
        {
            var oldRecipe = await _context.RecipeDetails
                                          .Where(r => r.ProductId == productId)
                                          .ToListAsync();

            if (oldRecipe.Any())
            {
                _context.RecipeDetails.RemoveRange(oldRecipe);
            }

            foreach (var item in newRecipe)
            {
                item.ProductId = productId;
                _context.RecipeDetails.Add(item);
            }

            await _context.SaveChangesAsync();
        }
    }
}