using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.BookRecommendation
{
    public class BookRecommendationDTO
    {

        public Guid BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? Description { get; set; }
        public double RecommendationScore { get; set; } = 0.0;
        public BookRecommendationDTO()
        {
            BookId = Guid.NewGuid();
            Title = string.Empty;
            Description = string.Empty;
            ThumbnailUrl = string.Empty;
        }

    }
}
