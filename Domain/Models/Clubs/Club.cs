using Domain.Models.Users;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Clubs
{
    public class Club
    {
        [Key]
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; }

        [Required]
        public string Code { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Description { get; set; } = string.Empty;

        public ICollection<User> Members { get; set; } = new List<User>();

    }
}
