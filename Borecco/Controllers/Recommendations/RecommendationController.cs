using Application.DTOs.BookRecommendation;
using Application.Mediator.Books.Commands;
using Cortex.Mediator;
using Domain.Services.ML;
using Microsoft.AspNetCore.Mvc;

namespace Borecco.Controllers.Recommendations
{
    public class RecommendationController : Controller
    {

        private readonly ILogger<RecommendationController> _logger;
        private readonly IMediator _mediator;

        public RecommendationController(ILogger<RecommendationController> logger,
            IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("api/[controller]/[action]/{id}")]
        public async Task<IActionResult> GetBookRecommendation(Guid id)
        {
            try
            {
                GetBookRecommendationsBasedOnBookQuery query = new GetBookRecommendationsBasedOnBookQuery(id);
                var prediction = await _mediator.SendQueryAsync<GetBookRecommendationsBasedOnBookQuery, List<BookRecommendationDTO>>(query);
                return Ok(prediction);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error getting book recommendation for book ID {BookId}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
