using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class CreateProductDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public int Category { get; set; }

        [Required]
        public int Stock { get; set; }

        public List<int> ModifierGroupIds { get; set; } = new List<int>();
    }
}