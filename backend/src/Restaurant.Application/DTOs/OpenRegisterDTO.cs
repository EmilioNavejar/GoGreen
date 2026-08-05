using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class OpenRegisterDTO
    {
        [Required]
        [Range(0, 100000, ErrorMessage = "El fondo de caja debe ser mayor o igual a 0.")]
        public decimal StartingCash { get; set; }
    }
}