using System.ComponentModel.DataAnnotations;
using Restaurant.Domain.Enums;

namespace Restaurant.Application.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Category { get; set; }

        [Required]
        public int Stock { get; set; }
        public bool IsActive { get; set; }
        
        public int CalculatedStock { get; set; } 

        public List<ModifierGroupDTO> ModifierGroups { get; set; } = new List<ModifierGroupDTO>();
    }
}