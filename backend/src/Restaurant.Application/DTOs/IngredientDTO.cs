namespace Restaurant.Application.DTOs
{
    public class IngredientDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal MinimumStockAlert { get; set; }
        public bool IsActive { get; set; }
    }
}