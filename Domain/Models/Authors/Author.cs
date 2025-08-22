using Domain.Models.Books;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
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
        [Newtonsoft.Json.JsonIgnore]
        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

        public Author() { 
            Id = Guid.NewGuid();
            Name = string.Empty;
            BirthDate = DateTime.MinValue;
            BookAuthors = new List<BookAuthor>();
        }

    }
}
