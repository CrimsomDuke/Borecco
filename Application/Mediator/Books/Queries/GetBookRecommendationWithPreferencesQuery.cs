using Application.DTOs.BookRecommendation;
using Cortex.Mediator.Queries;
using Shared.Enums;
using Shared.Filtering.Books;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Queries
{
    public class GetBookRecommendationWithPreferencesQuery : IQuery<List<BookRecommendationDTO>>
    {
        public Guid BookId { get; set; }
        public Guid UserId { get; set; }
        public BookRecommendationPreferences Preferences { get; set; }
        public int Limit { get; set; } = 10;
        public int SampleSize { get; set; } = 0;
        public RecommendationType Type { get; set; } = RecommendationType.Advanced;

        public GetBookRecommendationWithPreferencesQuery(Guid bookId, Guid userId, BookRecommendationPreferences preferences)
        {
            BookId = bookId;
            UserId = userId;
            Preferences = preferences;
            Type = RecommendationType.Advanced;
        }

        public GetBookRecommendationWithPreferencesQuery(Guid bookId, Guid userId, BookRecommendationPreferences preferences, 
            int limit, int sampleSize = 0, RecommendationType type = RecommendationType.Advanced)
        {
            BookId = bookId;
            UserId = userId;
            Preferences = preferences;
            Limit = limit;
            SampleSize = sampleSize;
            Type = type;
        }
    }
}
