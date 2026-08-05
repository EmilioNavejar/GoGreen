using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class CreateOrderDetailDTO
    {
        [Required]
        public int ProductId { get; set; }
        [Range(1,20)]
        public int Quantity { get; set; }
        public string? Note { get; set; }

        public int GuestNumber { get; set; }

        public string? Modifiers { get; set; }
        
    }
}