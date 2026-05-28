using Application.DTOs.Reviews;
using Application.Mediator.Reviews.Commands;
using Application.Mediator.Reviews.Queries;
using Cortex.Mediator;
using Domain.Models.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Pagination;
using System.Security.Claims;

namespace Borecco.Controllers.Reviews
{
    public class ReviewController : Controller
    {
        private readonly ILogger<ReviewController> _logger;
        private readonly IMediator _mediator;

        public ReviewController(ILogger<ReviewController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] ReviewCreateDTO reviewData)
        {

            string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
            Guid userId = Guid.Parse(idString);
            if (userId == Guid.Empty)
            {
                return BadRequest("User ID is missing or invalid.");
            }
            string error = ValidateReviewData(reviewData);
            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(new { Error = error });
            }

            try
            {
                CreateReviewCommand command = new CreateReviewCommand(reviewData, userId);
                Review theReview = await _mediator.SendCommandAsync<CreateReviewCommand, Review>(command);

                return Ok(theReview);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                {
                    _logger.LogWarning(ex, "Validation error creating review");
                    return BadRequest(new { Error = ex.Message });
                }
                _logger.LogError(ex, "Error creating review");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = "An error occurred while creating the review." });
            }
        }

        [HttpPost("api/[controller]/[action]/{id}")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] ReviewUpdateDTO reviewData)
        {
            string error = ValidateReviewData(reviewData);
            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(new { Error = error });
            }
            try
            {
                UpdateReviewCommand command = new UpdateReviewCommand(reviewData, id);
                Review review = await _mediator.SendCommandAsync<UpdateReviewCommand, Review>(command);
                return Ok(review);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating review");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = "An error occurred while updating the review." });
            }
        }

        [HttpDelete("api/[controller]/[action]/{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {

                string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
                Guid userId = Guid.Parse(idString);
                if (userId == Guid.Empty)
                {
                    return BadRequest("User ID is missing or invalid.");
                }

                DeleteReviewCommand command = new DeleteReviewCommand(id, userId);
                await _mediator.SendCommandAsync<DeleteReviewCommand, bool>(command);
                return Ok(new { Message = "Review deleted successfully." });
            }
            catch (Exception ex)
            {
                if(ex is ArgumentException || ex is InvalidOperationException)
                {
                    _logger.LogWarning(ex, "Validation error deleting review");
                    return BadRequest(new { Error = ex.Message });
                }
                _logger.LogError(ex, "Error deleting review");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = "An error occurred while deleting the review." });
            }
        }

        [HttpPost("api/[controller]/[action]/{id}")]
        [Authorize]
        public async Task<IActionResult> GetReviewsByBook(Guid id, [FromBody] SearchQuery searchQuery)
        {
            try
            {
                GetReviewsByBookQuery query = new GetReviewsByBookQuery(id, searchQuery);
                PagedBasedResult<Review> reviews = await _mediator.SendQueryAsync<GetReviewsByBookQuery, PagedBasedResult<Review>>(query);

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting reviews for book ID {BookId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = "An error occurred while retrieving reviews." });
            }
        }

        [HttpGet("api/[controller]/[action]/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetRecentReviewsByUser(Guid userId)
        {
            try
            {
                GetRecentReviewsOfUserQuery query = new GetRecentReviewsOfUserQuery(userId);
                PagedBasedResult<Review> reviews = await _mediator.SendQueryAsync<GetRecentReviewsOfUserQuery, PagedBasedResult<Review>>(query);

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent reviews for user ID {UserId}", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { Error = "An error occurred while retrieving recent reviews." });
            }
        }

        private string ValidateReviewData(ReviewCreateDTO reviewData)
        {
            if (reviewData is null)
            {
                return "No content in request for review creation";
            }
            if (string.IsNullOrWhiteSpace(reviewData.Comment))
            {
                return "Comment cannot be empty.";
            }
            if (reviewData.Rating < 0 || reviewData.Rating > 5)
            {
                return "Rating must be between 0 and 5.";
            }
            if (reviewData.BookId == Guid.Empty)
            {
                return "Book ID is required.";
            }
            return null;
        }

        private string ValidateReviewData(ReviewUpdateDTO reviewData)
        {
            if(reviewData is null)
            {
                return "No content in request for review creation";
            }
            if (string.IsNullOrWhiteSpace(reviewData.Comment))
            {
                return "Comment cannot be empty.";
            }
            if (reviewData.Rating < 0 || reviewData.Rating > 5)
            {
                return "Rating must be between 0 and 5.";
            }
            return null;
        }
    }
}
