using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class CloseRegisterDTO
    {
        [Required]
        [Range(0, 1000000, ErrorMessage = "Debes ingresar el total contado en caja.")]
        public decimal ActualCash { get; set; }
    }
}