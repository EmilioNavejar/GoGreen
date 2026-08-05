using System.ComponentModel.DataAnnotations;

namespace Restaurant.Domain.Entities
{
    public class OrderDetail
    {
        public int Id { get; set; }

        public int OrderId { get; set; } 
        public Order Order { get; set; }

        public int ProductId { get; set; } 
        public Product Product { get; set; }

        public int Quantity { get; set; } 
        public bool IsPaid { get; set; } = false;

        [MaxLength(50)]
        public string? Note { get; set; } 

        public int GuestNumber { get; set; } = 1;

        public string Status { get; set; } = "Pending";

        public string? Modifiers { get; set; }
    }
}