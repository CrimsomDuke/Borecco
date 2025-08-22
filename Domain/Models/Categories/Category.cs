using Domain.Models.Books;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Categories
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public List<BookCategory> BookCategories { get; set; } = new List<BookCategory>();

        public Category()
        {
            Id = Guid.Empty;
            Name = string.Empty;
            BookCategories = new List<BookCategory>();
        }
    }
}
