using System.ComponentModel.DataAnnotations;

namespace Restaurant.Domain.Entities
{
    public class ModifierOption
    {
        public int Id { get; set; }
        [MaxLength(30)]
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        
        public int ModifierGroupId { get; set; }
        public ModifierGroup ModifierGroup { get; set; } = null!;
    }
}