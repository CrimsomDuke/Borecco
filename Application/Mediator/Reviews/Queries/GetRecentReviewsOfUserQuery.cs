using Cortex.Mediator.Queries;
using Domain.Models.Reviews;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Reviews.Queries
{
    public class GetRecentReviewsOfUserQuery : IQuery<PagedBasedResult<Review>>
    {
        public Guid UserId { get; set; }
        
        public GetRecentReviewsOfUserQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
