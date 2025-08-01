using Domain.Models.Categories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Models.Books
{
    public class BookCategory
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid BookId { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
        public Book Book { get; set; }
        public Category Category { get; set; }


        public BookCategory()
        {
            Id = Guid.Empty;
            BookId = Guid.Empty;
            CategoryId = Guid.Empty;
            Book = new Book();
            Category = new Category();
        }
    }
}
