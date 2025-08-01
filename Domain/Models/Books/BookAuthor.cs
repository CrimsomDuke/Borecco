using Domain.Models.Authors;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Models.Books
{
    public class BookAuthor
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid BookId { get; set; }
        public Book Book { get; set; }

        [Required]
        public Guid AuthorId { get; set; }
        
        public Author Author { get; set; }

        public BookAuthor()
        {
            Id = Guid.Empty;
            BookId = Guid.Empty;
            AuthorId = Guid.Empty;
            Book = new Book();
            Author = new Author();
        }
    }
}
