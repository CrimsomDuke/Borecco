using Shared.Filtering.Books;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.ML
{
    public interface IBookRecommenderService
    {
        Task<List<(Guid, float)>> GetBookRecommendation(Guid bookId, int limit = 10, int sampleSize = 100);
        Task<List<(Guid, float)>> GetBookRecommendationsWithPreferences(Guid bookId, BookRecommendationPreferences preferences, int limit = 10, int sampleSize = 0);
    }
}
