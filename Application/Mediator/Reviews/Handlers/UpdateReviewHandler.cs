using Application.Mediator.Reviews.Commands;
using Cortex.Mediator.Commands;
using Domain.Models.Reviews;
using Domain.Repositories.Reviews;
using Domain.Repositories.Users;
using Domain.UnitOfWork;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Reviews.Handlers
{
    public class UpdateReviewHandler : ICommandHandler<UpdateReviewCommand, Review>
    {

        private readonly ILogger<CreateReviewHandler> _logger;
        private readonly IReviewRepository _reviewRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateReviewHandler(IReviewRepository reviewRepository, 
            IUnitOfWork unitOfWork,
            ILogger<CreateReviewHandler> logger)
        {
            _reviewRepository = reviewRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Review> Handle(UpdateReviewCommand command, CancellationToken cancellationToken)
        {
            try
            {
                Review? review = await _reviewRepository.GetByIdAsync(command.ReviewId);
                if (review == null)
                {
                    throw new ArgumentException("Review not found.");
                }

                review.Comment = command.ReviewData.Comment;
                review.Rating = command.ReviewData.Rating;

                _reviewRepository.Update(review);
                await _unitOfWork.Commit();

                return review;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error updating review");
                throw;
            }
        }
    }
}
