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
    public class GetReviewsByBookQuery : IQuery<PagedBasedResult<Review>>
    {
        public Guid BookId { get; set; }
        public SearchQuery SearchQuery { get; set; }

        public GetReviewsByBookQuery(Guid bookId, SearchQuery searchQuery)
        {
            BookId = bookId;
            SearchQuery = searchQuery;
        }
    }
}
