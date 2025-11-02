using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace APIPets.Models
{
    public class User
    {
        [Key]
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        [Required]
        [StringLength(100)]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        [StringLength (50)]
        public string Role { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    }
}
