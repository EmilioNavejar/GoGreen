using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class LoginRequestDTO
    {
        [Required]
        [RegularExpression("^[0-9]{4,6}$", ErrorMessage = "El PIN debe ser numérico de 4 a 6 dígitos.")]
        public string Pin { get; set; } = string.Empty;
    }
}