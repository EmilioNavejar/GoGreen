using Restaurant.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public int TableId { get; set; } 
        public Table Table { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int GuestCount {get;set;}

        [MaxLength(10)]
        public string OrderNumber { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        public string? PaymentMethod { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending; 
        public DateTime? PaidDate { get; set; }

        public decimal TipAmount { get; set; } = 0; 

        public int? WaiterId { get; set; }
        public User? Waiter { get; set; }

       
        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}