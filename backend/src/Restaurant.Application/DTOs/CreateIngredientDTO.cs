namespace Restaurant.Application.DTOs
{
   public class CreateIngredientDTO
    {
        public string Name { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal MinimumStockAlert { get; set; }
    }
}