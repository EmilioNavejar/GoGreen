namespace Restaurant.Application.DTOs
{
    public class ModifierGroupDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public List<ModifierOptionDTO> Options { get; set; } = new List<ModifierOptionDTO>();
    }
}