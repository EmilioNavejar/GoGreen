using System.ComponentModel.DataAnnotations;

namespace Restaurant.Domain.Entities
{
    public class Table
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(15)]
        public required string Name { get; set; } 

        public int Capacity { get; set; } 

        public bool IsActive { get; set; } = true;

        public int CurrentGuests { get; set; }

        public int UserId { get; set; }
    }
}