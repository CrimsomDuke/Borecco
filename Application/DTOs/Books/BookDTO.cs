using Domain.Models.Authors;
using Domain.Models.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Books
{
    public class BookDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? PublishedDate { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public string ThumbnailUrl { get; set; } = string.Empty;
        public List<Author> Authors { get; set; } = new List<Author>();
        public List<Category> Categories { get; set; } = new List<Category>();

    }
}
