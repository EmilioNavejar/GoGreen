namespace Restaurant.Application.DTOs
{
    public class OrderDTO{
        public int Id { get; set; }
        public required string OrderNumber { get; set; }
        public int TableId { get; set; }
        public string? TableName  { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<OrderDetailDTO> Items { get; set; }
        
    }
}