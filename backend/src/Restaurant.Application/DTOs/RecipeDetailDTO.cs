namespace Restaurant.Application.DTOs
{
    public class RecipeDetailDTO
    {
        public int IngredientId { get; set; }
        
        public string? IngredientName { get; set; } 
        public string? UnitOfMeasure { get; set; }
        
        public decimal QuantityNeeded { get; set; }
    }
}