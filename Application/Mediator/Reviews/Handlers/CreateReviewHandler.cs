using Application.Mediator.Reviews.Commands;
using Cortex.Mediator.Commands;
using Domain.Models.Reviews;
using Domain.Repositories.Reviews;
using Domain.Repositories.Users;
using Domain.Services.Achievments;
using Domain.UnitOfWork;
using Microsoft.Extensions.Logging;
using Shared.Constants;

namespace Application.Mediator.Reviews.Handlers
{
    public class CreateReviewHandler : ICommandHandler<CreateReviewCommand, Review>
    {

        private readonly ILogger<CreateReviewHandler> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAchievementEngine _achievementEngine;

        public CreateReviewHandler(IUserRepository userRepository, IReviewRepository reviewRepository, 
            IUnitOfWork unitOfWork,
            ILogger<CreateReviewHandler> logger, IAchievementEngine achievementEngine)
        {
            _userRepository = userRepository;
            _reviewRepository = reviewRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _achievementEngine = achievementEngine;
        }

        public async Task<Review> Handle(CreateReviewCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(command.ReviewDTO.UserId);
                if (user == null)
                {
                    throw new ArgumentException("User not found.");
                }

                var existsReview = await _reviewRepository.GetByBookAndUserAsync(command.ReviewDTO.BookId, command.ReviewDTO.UserId);
                if (existsReview != null)
                {
                    throw new ArgumentException("Review already exists for this book by this user.");
                }

                var review = new Review
                {
                    BookId = command.ReviewDTO.BookId,
                    UserId = command.ReviewDTO.UserId,
                    Rating = command.ReviewDTO.Rating,
                    Comment = command.ReviewDTO.Comment,
                    CreatedAt = DateTime.UtcNow
                };

                await _achievementEngine.CheckNewAchievementUnlocked(user);

                user.Score += NumericConstants.POINTS_PER_REVIEW;
                _userRepository.Update(user);

                await _reviewRepository.CreateAsync(review);
                await _unitOfWork.Commit();

                return review;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error creating review for book {BookId} by user {UserId}", 
                    command.ReviewDTO.BookId, command.ReviewDTO.UserId);
                throw;
            }
        }
    }
}
    