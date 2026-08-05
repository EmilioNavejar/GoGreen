using System.ComponentModel.DataAnnotations;

namespace Restaurant.Domain.Entities
{
    public class Ingredient
    {
        [Required]
        [MaxLength(50)]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [MaxLength(15)]

        public string UnitOfMeasure { get; set; } = string.Empty;
        
        public decimal CurrentStock { get; set; }
        
        public decimal MinimumStockAlert { get; set; } 
        
        public bool IsActive { get; set; } = true;
    }
}