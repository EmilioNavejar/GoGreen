using System.ComponentModel.DataAnnotations;
using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities
{
    public class User
    {
      public int Id { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(256)]
        public string PinHash { get; set; } = string.Empty; 
        
        public UserRole Role { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}