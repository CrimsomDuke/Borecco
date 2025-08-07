using Application.Mediator.Reviews.Queries;
using Cortex.Mediator.Queries;
using Domain.Models.Reviews;
using Domain.Repositories.Reviews;
using Microsoft.Extensions.Logging;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Reviews.Handlers
{
    public class GetRecentReviewsOfUserHandler : IQueryHandler<GetRecentReviewsOfUserQuery, PagedBasedResult<Review>>
    {

        private readonly ILogger<GetRecentReviewsOfUserHandler> _logger;
        private readonly IReviewRepository _reviewRepository;

        public GetRecentReviewsOfUserHandler(IReviewRepository reviewRepository, ILogger<GetRecentReviewsOfUserHandler> logger)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
        }

        public async Task<PagedBasedResult<Review>> Handle(GetRecentReviewsOfUserQuery query, CancellationToken cancellationToken)
        {
            try
            {
                PagedBasedResult<Review> result = await _reviewRepository.GetRecentByUserId(query.UserId);
                return result;
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recent reviews of user {UserId}", query.UserId);
                throw;
            }
        }
    }
}
