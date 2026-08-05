namespace Restaurant.Application.DTOs
{
    public class TableDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int CurrentGuests { get; set; }
    }
}