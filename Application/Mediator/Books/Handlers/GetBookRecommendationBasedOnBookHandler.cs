using Application.DTOs.BookRecommendation;
using Application.Mediator.Books.Commands;
using Cortex.Mediator.Commands;
using Cortex.Mediator.Queries;
using Domain.Repositories.Books;
using Domain.Services.ML;
using Microsoft.Extensions.Logging;
using Shared.Utils.Constants;
using Shared.Utils.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Handlers
{
    public class GetBookRecommendationBasedOnBookHandler : IQueryHandler<GetBookRecommendationsBasedOnBookQuery, List<BookRecommendationDTO>>
    {

        private readonly ILogger<GetBookRecommendationBasedOnBookHandler> _logger;
        private readonly IBookRepository _bookRepository;
        private readonly IBookRecommenderService _bookRecommenderService;

        public GetBookRecommendationBasedOnBookHandler(ILogger<GetBookRecommendationBasedOnBookHandler> logger,
            IBookRepository bookRepository,
            IBookRecommenderService bookRecommenderService)
        {
            _logger = logger;
            _bookRepository = bookRepository;
            _bookRecommenderService = bookRecommenderService;
        }

        public async Task<List<BookRecommendationDTO>> Handle(GetBookRecommendationsBasedOnBookQuery command, CancellationToken cancellationToken)
        {
            try
            {
                int totalBooks = await _bookRepository.TotalAsync();
                if (command.SampleSize == 0)
                {
                    command.SampleSize = MathHelper.YamanesFormula(totalBooks, NumericConstants.DEFAULT_ERROR_MARGIN);
                }

                List<(Guid, float)> recommendations = await _bookRecommenderService.GetBookRecommendation(command.BookId, command.Limit, command.SampleSize);

                if (recommendations == null || !recommendations.Any())
                {
                    _logger.LogDebug("No recommendations found for book ID {BookId}", command.BookId);
                    return new List<BookRecommendationDTO>();
                }

                List<BookRecommendationDTO> bookRecommendations = new List<BookRecommendationDTO>();

                foreach (var recommendation in recommendations)
                {
                    var book = await _bookRepository.GetByIdAsync(recommendation.Item1);
                    if (book != null)
                    {
                        bookRecommendations.Add(new BookRecommendationDTO
                        {
                            BookId = book.Id,
                            Title = book.Title,
                            ThumbnailUrl = book.ThumbnailUrl,
                            Description = book.Description,
                            RecommendationScore = recommendation.Item2
                        });
                    }
                }

                return bookRecommendations;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching book recommendations.");
                throw;
            }
        }
    }
}
