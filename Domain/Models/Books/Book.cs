using Domain.Models.Authors;
using Domain.Models.Categories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Books
{
    public class Book
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [MaxLength(300)]
        public string Title { get; set; }

        [MaxLength(3000)]
        public string Description { get; set; }

        public string? ISBN { get; set; }

        public string? ThumbnailUrl { get; set; }

        public int NumberOfPages { get; set; } = 0;

        [MaxLength(300)]
        public string? Publisher { get; set; }

        public DateTime? PublishedDate { get; set; }

        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public List<BookCategory> BookCategories { get; set; } = new List<BookCategory>();

        public Book()
        {
            Id = Guid.NewGuid();
            Title = string.Empty;
            Description = string.Empty;
            Publisher = string.Empty;
            PublishedDate = DateTime.MinValue;
            ThumbnailUrl = string.Empty;
            BookAuthors = new List<BookAuthor>();
            BookCategories = new List<BookCategory>();
        }

    }
}
