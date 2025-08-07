using Application.DTOs.Books;
using Application.Mediator.Books.Queries;
using Cortex.Mediator.Queries;
using Domain.Repositories.Books;
using Domain.Repositories.Reviews;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Handlers
{
    public class GetBookOfTheMonthHandler : IQueryHandler<GetBookOfTheMonthQuery, BookOfTheMonthDTO>
    {

        private readonly IBookRepository _bookRepository;
        private readonly ILogger<GetBookOfTheMonthHandler> _logger;
        private readonly IReviewRepository _reviewRepository;


        public GetBookOfTheMonthHandler(IBookRepository bookRepository, ILogger<GetBookOfTheMonthHandler> logger, IReviewRepository reviewRepository)
        {
            _bookRepository = bookRepository;
            _logger = logger;
            _reviewRepository = reviewRepository;
        }

        public async Task<BookOfTheMonthDTO> Handle(GetBookOfTheMonthQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var (bookId, averageRating) = await _reviewRepository.GetBookOfTheMonthBasedOnReviewAverage();
                if (bookId == Guid.Empty)
                {
                    _logger.LogWarning("No book found for the book of the month.");
                    return null;
                }

                var book = await _bookRepository.GetByIdAsync(bookId);
                if (book == null)
                {
                    _logger.LogWarning("Book with ID {BookId} not found.", bookId);
                    return null;
                }
                BookOfTheMonthDTO bookOfTheMonth = new BookOfTheMonthDTO
                {
                    Title = book.Title,
                    Description = book.Description,
                    ThumbnailUrl = book.ThumbnailUrl,
                    BookId = book.Id,
                    AverageRating = averageRating,
                };

                return bookOfTheMonth;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the book of the month.");
                throw new ApplicationException("An error occurred while getting the book of the month.", ex);
            }
        }
    }
}
