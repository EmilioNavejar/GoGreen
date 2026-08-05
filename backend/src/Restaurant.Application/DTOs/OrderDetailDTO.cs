namespace Restaurant.Application.DTOs
{
    public class OrderDetailDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; }

        public decimal Price { get; set; }
        public int GuestNumber { get; set; }
        public bool IsPaid { get; set; }
        public int CategoryId { get; set; }

        public string Status { get; set; } = "Pending";

        public string? Modifiers { get; set; }
    }
}