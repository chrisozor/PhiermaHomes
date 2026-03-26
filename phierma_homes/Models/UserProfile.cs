using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phierma_homes.Models
{
    public class UserProfile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required] // 🔴 FIX
        [EmailAddress]
        public string Email { get; set; }

        public string Address { get; set; }
        public string Role { get; set; }

        public string PasswordHash { get; set; }

        [NotMapped]
        [MinLength(8)]
        public string Password { get; set; }

        [NotMapped]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [StringLength(100)]
        public string Description { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }

        public string ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

}
