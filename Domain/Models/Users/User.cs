using Domain.Models.Clubs;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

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

        public int Score { get; set; } = 0;

        public Guid? ClubId { get; set; } = Guid.Empty;
        public Club? Club { get; set; }

        public List<UserAchievement> Achievements { get; set; } = new List<UserAchievement>();

        public User()
        {
            Id = Guid.NewGuid();
            Username = string.Empty;
            Email = string.Empty;
            PasswordHash = string.Empty;
            IsAdmin = false;
            BirthDate = null;
            Score = 0;
            Achievements = new List<UserAchievement>();
        }
    }
}
