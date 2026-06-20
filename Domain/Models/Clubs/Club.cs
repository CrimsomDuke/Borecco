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
        [MaxLength(10)]
        public string Code { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Description { get; set; } = string.Empty;

        public string HexRepresentativeColor { get; set; } = "#808080"; //default gray

        public ICollection<User> Members { get; set; } = new List<User>();

    }
}
