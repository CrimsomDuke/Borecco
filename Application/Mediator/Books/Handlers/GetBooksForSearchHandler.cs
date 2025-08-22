using Application.DTOs.Books;
using Application.Mediator.Books.Queries;
using Application.Profiling.Books;
using Cortex.Mediator.Queries;
using Domain.Models.Books;
using Domain.Repositories.Books;
using Infraestructure.Repositories.Books;
using Microsoft.Extensions.Logging;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Handlers
{
    public class GetBooksForSearchHandler : IQueryHandler<GetBooksForSearchQuery, PagedBasedResult<BookDTO>>
    {

        private readonly IBookRepository _bookRepository;
        private readonly ILogger<GetBooksForSearchHandler> _logger;

        public GetBooksForSearchHandler(IBookRepository bookRepository, ILogger<GetBooksForSearchHandler> logger)
        {
            this._bookRepository = bookRepository;
            _logger = logger;
        }

        public async Task<PagedBasedResult<BookDTO>> Handle(GetBooksForSearchQuery query, CancellationToken cancellationToken)
        {
            query.SearchQuery.PageSize = query.SearchQuery.PageSize <= 100 ? query.SearchQuery.PageSize : 100;

            try
            {
                PagedBasedResult<Book> result = await _bookRepository.GetBySearch(query.SearchQuery);
                if (!result.IsSuccess)
                {
                    _logger.LogError("Error fetching books for search: {ErrorMessage}", result.ErrorMessage);
                    return new PagedBasedResult<BookDTO>
                    {
                        IsSuccess = false,
                        ErrorMessage = result.ErrorMessage
                    };
                }

                List<BookDTO> bookDTOs = result.Items.Select(book => BookProfiling.FromModel(book)).ToList();

                return new PagedBasedResult<BookDTO>
                {
                    IsSuccess = true,
                    Items = bookDTOs,
                    TotalCount = result.TotalCount,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize
                };
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching books for search.");
                return new PagedBasedResult<BookDTO>
                {
                    IsSuccess = false,
                    ErrorMessage = "Internal server error while fetching books."
                };
            }
        }
    }
}
