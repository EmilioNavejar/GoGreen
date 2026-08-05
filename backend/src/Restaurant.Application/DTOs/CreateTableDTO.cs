using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class CreateTableDTO
    {
        [Required]
        public required string Name { get; set; } 
        public int Capacity { get; set; } 
    }
}