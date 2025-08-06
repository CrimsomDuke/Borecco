using Application.DTOs.BookRecommendation;
using Application.Mediator.Books.Queries;
using Cortex.Mediator.Queries;
using Domain.Models.Books;
using Domain.Repositories.Books;
using Domain.Services.ML;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Handlers
{
    public class GetBookRecommendationWithPreferencesHandler
        : IQueryHandler<GetBookRecommendationWithPreferencesQuery, List<BookRecommendationDTO>>
    {

        private readonly IBookRecommenderService _bookRecommenderService;
        private readonly ILogger<GetBookRecommendationWithPreferencesHandler> _logger;
        private readonly IBookRepository _bookRepository;

        public GetBookRecommendationWithPreferencesHandler(IBookRecommenderService bookRecommenderService,
            ILogger<GetBookRecommendationWithPreferencesHandler> logger,
            IBookRepository bookRepository)
        {
            _bookRecommenderService = bookRecommenderService;
            _logger = logger;
            _bookRepository = bookRepository;
        }

        public async Task<List<BookRecommendationDTO>> Handle(GetBookRecommendationWithPreferencesQuery query, CancellationToken cancellationToken)
        {
            try
            {
                bool bookExists = await _bookRepository.GetByIdAsync(query.BookId) != null;
                if (!bookExists)
                {
                    _logger.LogWarning("Book with ID {BookId} not found.", query.BookId);
                    throw new ArgumentException($"Book with ID {query.BookId} not found.");
                }

                List<(Guid, float)> recommendationsScores =
                    await _bookRecommenderService.GetBookRecommendationsWithPreferences(query.BookId, 
                        query.Preferences, query.Limit, query.SampleSize);


                List<BookRecommendationDTO> recommendations = new List<BookRecommendationDTO>();
                foreach(var (bookId, score) in recommendationsScores)
                {
                    Book? theBook = await _bookRepository.GetByIdAsync(bookId);
                    if(theBook != null)
                    {
                        recommendations.Add(new BookRecommendationDTO
                        {
                            Title = theBook.Title,
                            BookId = theBook.Id,
                            Description = theBook.Description,
                            ThumbnailUrl = theBook.ThumbnailUrl,
                            RecommendationScore = score

                        });
                    }
                }

                return recommendations;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while generating book recommendation with preferences for book ID {BookId}", query.BookId);
                throw;
            }
        }
    }
}
