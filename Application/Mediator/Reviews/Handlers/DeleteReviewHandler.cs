using Application.Mediator.Reviews.Commands;
using Cortex.Mediator.Commands;
using Domain.Repositories.Reviews;
using Domain.UnitOfWork;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Reviews.Handlers
{
    public class DeleteReviewHandler : ICommandHandler<DeleteReviewCommand, bool>
    {

        private readonly IReviewRepository _reviewRepository;
        private readonly ILogger<DeleteReviewHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteReviewHandler(IReviewRepository reviewRepository, ILogger<DeleteReviewHandler> logger, IUnitOfWork unitOfWork)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteReviewCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var review = await _reviewRepository.GetByIdAsync(command.ReviewId);
                if (review == null)
                {
                    throw new ArgumentException("Review not found.");
                }

                if(review.UserId != command.UserId)
                {
                    throw new ArgumentException("You do not have permission to delete this review.");
                }
                await _reviewRepository.RemoveAsync(command.ReviewId);
                await _unitOfWork.Commit();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting review with ID {ReviewId}", command.ReviewId);
                throw;
            }
        }
    }
}
