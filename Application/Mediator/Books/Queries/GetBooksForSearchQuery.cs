using Application.DTOs.Books;
using Cortex.Mediator.Queries;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Queries
{
    public class GetBooksForSearchQuery : IQuery<PagedBasedResult<BookDTO>>
    {
        public SearchQuery SearchQuery { get; set; }

        public GetBooksForSearchQuery(SearchQuery searchQuery)
        {
            SearchQuery = searchQuery;
        }
    }
}
