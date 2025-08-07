using Application.DTOs.BookRecommendation;
using Application.Mediator.Books.Commands;
using Application.Mediator.Books.Queries;
using Cortex.Mediator;
using Domain.Repositories.Books;
using Domain.Services.ML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Shared.Constants;
using Shared.Filtering.Books;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace Borecco.Controllers.Recommendations
{
    public class RecommendationController : Controller
    {

        private readonly ILogger<RecommendationController> _logger;
        private readonly IMediator _mediator;
        private readonly IBookRepository _bookRepository;

        public RecommendationController(ILogger<RecommendationController> logger,
            IMediator mediator, IBookRepository bookRepository)
        {
            _logger = logger;
            _mediator = mediator;
            _bookRepository = bookRepository;
        }

        [HttpGet("api/[controller]/[action]/{id}")]
        [Authorize]
        public async Task<IActionResult> GetBookRecommendation(Guid id)
        {
            try
            {
                string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
                Guid userId = Guid.Parse(idString);
                if (userId == Guid.Empty)
                {
                    return BadRequest("User ID is missing or invalid.");
                }

                GetBookRecommendationsBasedOnBookQuery query = new GetBookRecommendationsBasedOnBookQuery(id, userId);
                var prediction = await _mediator.SendQueryAsync<GetBookRecommendationsBasedOnBookQuery, List<BookRecommendationDTO>>(query);
                return Ok(prediction);
            }
            catch(Exception ex)
            {
                if(ex is ArgumentException || ex is KeyNotFoundException)
                {
                    _logger.LogWarning(ex, "Invalid request for book recommendation for book ID {BookId}", id);
                    return BadRequest(ex.Message);
                }
                _logger.LogError(ex, "Error getting book recommendation for book ID {BookId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("api/[controller]/[action]/{id}")]
        public async Task<IActionResult> GetAdvancedBookRecommendation(Guid id, [FromBody] BookRecommendationPreferences preferences)
        {
            try
            {
                string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
                Guid userId = Guid.Parse(idString);
                if (userId == Guid.Empty)
                {
                    return BadRequest("User ID is missing or invalid.");
                }

                if (preferences == null)
                {
                    return BadRequest("Preferences cannot be null.");
                }

                GetBookRecommendationWithPreferencesQuery query = new GetBookRecommendationWithPreferencesQuery(id, userId, preferences);
                List<BookRecommendationDTO> recommendations = await _mediator
                    .SendQueryAsync<GetBookRecommendationWithPreferencesQuery, List<BookRecommendationDTO>>(query);

                return Ok(recommendations);
            }catch(Exception ex)
            {
                if(ex is ArgumentException || ex is KeyNotFoundException)
                {
                    _logger.LogWarning(ex, "Invalid request for book recommendation with preferences for book ID {BookId}", id);
                    return BadRequest(ex.Message);
                }
                _logger.LogError(ex, "Error while generating recommendation");
                return StatusCode(500, "Error while generating recommendation");
            }
        }

        [HttpPost("api/[controller]/[action]/{id}")]
        [Authorize]
        public async Task<IActionResult> GetCompleteBookRecommendation(Guid id, [FromBody] BookRecommendationPreferences preferences)
        {
            try
            {
                string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
                Guid userId = Guid.Parse(idString);
                if (userId == Guid.Empty)
                {
                    return BadRequest("User ID is missing or invalid.");
                }

                if (preferences == null)
                {
                    return BadRequest("Preferences cannot be null.");
                }

                int totalBooks = await _bookRepository.TotalAsync();

                GetBookRecommendationWithPreferencesQuery query = 
                    new GetBookRecommendationWithPreferencesQuery(id, userId, preferences,
                        NumericConstants.DEFAULT_MAX_BOOKS, totalBooks, Shared.Enums.RecommendationType.Complete);

                List<BookRecommendationDTO> recommendations = await _mediator
                    .SendQueryAsync<GetBookRecommendationWithPreferencesQuery, List<BookRecommendationDTO>>(query);

                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is KeyNotFoundException)
                {
                    _logger.LogWarning(ex, "Invalid request for book recommendation with preferences for book ID {BookId}", id);
                    return BadRequest(ex.Message);
                }
                _logger.LogError(ex, "Error while generating recommendation");
                return StatusCode(500, "Error while generating recommendation");
            }
        }
    }
}
