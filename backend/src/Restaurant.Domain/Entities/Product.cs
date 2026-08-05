using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Name { get; set; }
        [MaxLength(200)]
        public string Description { get; set; }
        public ProductCategory Category { get; set; } = ProductCategory.General;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        public int Stock { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public List<RecipeDetail> Recipe { get; set; } = new List<RecipeDetail>();

        public ICollection<ModifierGroup> ModifierGroups { get; set; } = new List<ModifierGroup>();


        [NotMapped]
        public int CalculatedStock
        {
            get
            {
                if (Recipe == null || !Recipe.Any()) return Stock;

                int minPortions = int.MaxValue;
                foreach (var item in Recipe)
                {
                    if (item.Ingredient == null || item.QuantityNeeded <= 0) continue;

                    int portions = (int)(item.Ingredient.CurrentStock / item.QuantityNeeded);

                    if (portions < minPortions)
                    {
                        minPortions = portions;
                    }
                }

                return minPortions == int.MaxValue ? 0 : (minPortions < 0 ? 0 : minPortions);
            }


        }
    }
}
