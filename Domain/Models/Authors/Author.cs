using Domain.Models.Books;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Authors
{
    public class Author
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        public DateTime? BirthDate { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();

        public Author() { 
            Id = Guid.NewGuid();
            Name = string.Empty;
            Books = new List<Book>();
            BirthDate = DateTime.MinValue;
        }

    }
}
