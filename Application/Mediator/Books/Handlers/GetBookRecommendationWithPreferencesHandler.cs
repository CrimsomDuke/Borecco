using Application.DTOs.BookRecommendation;
using Application.Mediator.Books.Queries;
using Cortex.Mediator.Queries;
using Domain.Models.Books;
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
    public class GetBookRecommendationWithPreferencesHandler
        : IQueryHandler<GetBookRecommendationWithPreferencesQuery, List<BookRecommendationDTO>>
    {

        private readonly IBookRecommenderService _bookRecommenderService;
        private readonly ILogger<GetBookRecommendationWithPreferencesHandler> _logger;
        private readonly IBookRepository _bookRepository;
        private readonly IRecommendationRequestRepository _recoRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetBookRecommendationWithPreferencesHandler(IBookRecommenderService bookRecommenderService,
            ILogger<GetBookRecommendationWithPreferencesHandler> logger,
            IBookRepository bookRepository,
            IRecommendationRequestRepository recoRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _bookRecommenderService = bookRecommenderService;
            _logger = logger;
            _bookRepository = bookRepository;
            _recoRepository = recoRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<BookRecommendationDTO>> Handle(GetBookRecommendationWithPreferencesQuery query, CancellationToken cancellationToken)
        {
            try
            {

                User? user = await _userRepository.GetByIdAsync(query.UserId);
                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found.", query.UserId);
                    throw new ArgumentException($"User with ID {query.UserId} not found.");
                }

                int requiredScore = GlobalHelper.GetRequiredScoreForRecommendation(query.Type);
                if (user.Score < requiredScore)
                {
                    throw new ArgumentException($"User does not have enough score to request this type of recommendation. Required: {requiredScore}, Current: {user.Score}");
                }

                var (isUserAbleToRequest, remaining) = await IsUserValidForRecommendation(user, query.Type);
                if (!isUserAbleToRequest)
                {
                    throw new ArgumentException($"You have recently requested recommendations. Please wait {remaining} minutes before making another request.");
                }

                if (query.SampleSize == 0)
                {
                    int totalBooks = await _bookRepository.TotalAsync();
                    if (query.SampleSize == 0)
                    {
                        query.SampleSize = MathHelper.YamanesFormula(totalBooks, NumericConstants.DEFAULT_ERROR_MARGIN);
                    }
                }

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
                foreach (var (bookId, score) in recommendationsScores)
                {
                    Book? theBook = await _bookRepository.GetByIdAsync(bookId);
                    if (theBook != null)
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

                //Register recommendation request
                await _recoRepository.CreateAsync(new RecommendationRequest
                {
                    UserId = query.UserId,
                    RequestDate = DateTime.UtcNow,
                    Type = query.Type
                });

                user.Score -= NumericConstants.POINTS_PER_RECOMMENDATION_REQUEST_COMPLETE;
                _userRepository.Update(user);

                await _unitOfWork.Commit();

                return recommendations;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while generating book recommendation with preferences for book ID {BookId}", query.BookId);
                throw;
            }
        }

        private async Task<(bool, int)> IsUserValidForRecommendation(User user, RecommendationType type)
        {
            RecommendationRequest? lastRequest = await _recoRepository.GetLastByUserAndType(user.Id, type);
            if (lastRequest == null)
            {
                return (true, 0);
            }

            TimeSpan timeSinceLastRequest = DateTime.UtcNow - lastRequest.RequestDate;
            int remainingMinutes = (int)(GlobalHelper.GetCorrespondentTimeLapse(type) - timeSinceLastRequest.TotalMinutes);
            return (timeSinceLastRequest.TotalMinutes > GlobalHelper.GetCorrespondentTimeLapse(type), remainingMinutes);
        }
    }
}
