using Domain.Models.Reviews;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Reviews
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<PagedBasedResult<Review>> GetByBookId(Guid bookId, SearchQuery searchQuery);
        Task<PagedBasedResult<Review>> GetRecentByUserId(Guid userId);
        Task<Review?> GetByBookAndUserAsync(Guid bookId, Guid userId);
        Task<(Guid, decimal)> GetBookOfTheMonthBasedOnReviewAverage();
        Task<decimal> GetAverageRatingByBook(Guid bookId);
    }
}
