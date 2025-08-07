using Domain.Models.Books;
using Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Reviews
{
    public class Review
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Comment { get; set; }

        [Required]
        public decimal Rating { get; set; } 

        [Required]
        public Guid BookId { get; set; }
        public Book Book { get; set; }

        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Review()
        {
            Id = Guid.Empty;
            Comment = string.Empty;
            Rating = 0.0m;
            BookId = Guid.Empty;
            UserId = Guid.Empty;
            Book = new Book();
            User = new User();
            CreatedAt = DateTime.UtcNow;
        }
    }
}
