using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace Domain.Models.Users
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; }

        [Required]
        public bool IsAdmin { get; set; } = false;

        [AllowNull]
        public DateTime? BirthDate { get; set; }

        [AllowNull]
        public Guid? DetailsId { get; set; }
        
        public User()
        {
            Id = Guid.NewGuid();
            Username = string.Empty;
            Email = string.Empty;
            PasswordHash = string.Empty;
            IsAdmin = false;
            BirthDate = null;
        }
    }
}
