namespace Restaurant.Domain.Entities
{
    public class ModifierGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "checkbox";

        public ICollection<ModifierOption> Options { get; set; } = new List<ModifierOption>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}