using Application.DTOs.BookRecommendation;
using Application.Mediator.Books.Commands;
using Cortex.Mediator.Queries;
using Domain.Models.Recommendations;
using Domain.Models.Users;
using Domain.Repositories.Books;
using Domain.Repositories.Recommendations;
using Domain.Repositories.Users;
using Domain.Services.ML;
using Domain.UnitOfWork;
using Microsoft.Extensions.Logging;
using Shared.Constants;
using Shared.Enums;
using Shared.Helpers;

namespace Application.Mediator.Books.Handlers
{
    public class GetBookRecommendationBasedOnBookHandler : IQueryHandler<GetBookRecommendationsBasedOnBookQuery, List<BookRecommendationDTO>>
    {

        private readonly ILogger<GetBookRecommendationBasedOnBookHandler> _logger;
        private readonly IBookRepository _bookRepository;
        private readonly IBookRecommenderService _bookRecommenderService;
        private readonly IRecommendationRequestRepository _recoRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetBookRecommendationBasedOnBookHandler(ILogger<GetBookRecommendationBasedOnBookHandler> logger,
            IBookRepository bookRepository,
            IBookRecommenderService bookRecommenderService,
            IRecommendationRequestRepository recoRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _bookRepository = bookRepository;
            _bookRecommenderService = bookRecommenderService;
            _recoRepository = recoRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<BookRecommendationDTO>> Handle(GetBookRecommendationsBasedOnBookQuery command, CancellationToken cancellationToken)
        {
            try
            {
                User? user = await _userRepository.GetByIdAsync(command.UserId);
                if (user == null)
                {
                    throw new KeyNotFoundException("User not found.");
                }

                int requiredScore = GlobalHelper.GetRequiredScoreForRecommendation(command.Type);
                if (user.Score < requiredScore)
                {
                    throw new ArgumentException($"User does not have enough score to request this type of recommendation. Required: {requiredScore}, Current: {user.Score}");
                }


                bool isUserAbleToRequest = await IsUserValidForRecommendation(command.UserId, command.Type);
                if (!isUserAbleToRequest)
                {
                    throw new ArgumentException("You have recently requested recommendations. Please wait before making another request.");
                }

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

                //Register recommendation request
                await _recoRepository.CreateAsync(new RecommendationRequest
                {
                    UserId = command.UserId,
                    RequestDate = DateTime.UtcNow,
                    Type = command.Type
                });

                user.Score -= NumericConstants.POINTS_PER_RECOMMENDATION_REQUEST_BASIC;
                _userRepository.Update(user);

                await _unitOfWork.Commit();

                return bookRecommendations;
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is KeyNotFoundException)
                {
                    _logger.LogWarning(ex, "Invalid request for book recommendations for book ID {BookId}", command.BookId);
                    throw;
                }
                _logger.LogError(ex, "An error occurred while fetching book recommendations.");
                throw;
            }
        }

        private async Task<bool> IsUserValidForRecommendation(Guid userId, RecommendationType type)
        {
            RecommendationRequest? lastRequest = await _recoRepository.GetLastByUserAndType(userId, type);
            if (lastRequest == null)
            {
                return true;
            }

            TimeSpan timeSinceLastRequest = DateTime.UtcNow - lastRequest.RequestDate;
            return timeSinceLastRequest.TotalMinutes > GlobalHelper.GetCorrespondentTimeLapse(type);
        }
    }
}
