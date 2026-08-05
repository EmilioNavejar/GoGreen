using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class CreateOrderDTO {
        [Required]
        public int TableId { get; set; }
        public int GuestCount {get;set;}

        public int WaiterId { get; set; }

        [MinLength(1,ErrorMessage ="La orden debe tener al menos un producto")]
        public List<CreateOrderDetailDTO> Items { get; set; } = new List<CreateOrderDetailDTO>();
    }
}