using Application.Mediator.Books.Queries;
using Cortex.Mediator.Queries;
using Domain.Repositories.Reviews;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Handlers
{
    public class GetAverageRatingFromBookHandler : IQueryHandler<GetAverageRatingFromBookQuery, decimal>
    {
        private readonly ILogger<GetAverageRatingFromBookHandler> _logger;
        private readonly IReviewRepository _reviewRepository;

        public GetAverageRatingFromBookHandler(ILogger<GetAverageRatingFromBookHandler> logger, IReviewRepository reviewRepository)
        {
            _logger = logger;
            _reviewRepository = reviewRepository;
        }

        public async Task<decimal> Handle(GetAverageRatingFromBookQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var averageRating = await _reviewRepository.GetAverageRatingByBook(query.BookId);
                return averageRating;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting average rating for book with ID {BookId}", query.BookId);
                throw;
            }
        }
    }
}
