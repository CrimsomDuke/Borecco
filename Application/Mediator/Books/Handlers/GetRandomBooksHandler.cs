using Application.DTOs.Books;
using Application.Mediator.Books.Queries;
using Application.Profiling.Books;
using Cortex.Mediator.Queries;
using Domain.Models.Books;
using Domain.Repositories.Books;
using Microsoft.Extensions.Logging;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Handlers
{
    public class GetRandomBooksHandler : IQueryHandler<GetRandomBooksQuery, List<BookDTO>>
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<GetRandomBooksHandler> _logger;

        public GetRandomBooksHandler(IBookRepository bookRepository, ILogger<GetRandomBooksHandler> logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        public async Task<List<BookDTO>> Handle(GetRandomBooksQuery query, CancellationToken cancellationToken)
        {
            try
            {
                List<Book> theList = await _bookRepository.GetNByRandom(query.Number);
                List<BookDTO> dtoList = theList.Select(b => BookProfiling.FromModel(b)).ToList();

                return dtoList;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching random books.");
                throw;
            }
        }
    }
}
