using Application.DTOs.Books;
using Application.Mediator.Books.Queries;
using Application.Profiling.Books;
using Cortex.Mediator;
using Domain.Models.Books;
using Domain.Repositories.Books;
using Domain.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Pagination;

namespace Borecco.Controllers.Books
{
    public class BookController : Controller
    {

        private readonly ILogger<BookController> _logger;
        private readonly IBookRepository _bookRepository;
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public BookController(ILogger<BookController> logger, IBookRepository bookRepository,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _logger = logger;
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        [HttpPost("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> Search([FromBody] SearchQuery searchQuery)
        {
            try
            {

                searchQuery.PageSize = searchQuery.PageSize <= 100 ? searchQuery.PageSize : 100;

                GetBooksForSearchQuery query = new GetBooksForSearchQuery(searchQuery);

                PagedBasedResult<BookDTO> result = 
                    await _mediator.SendQueryAsync<GetBooksForSearchQuery, PagedBasedResult<BookDTO>>(query);

                return Json(result);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException)
                {
                    return BadRequest("Invalid argument provided while fetching books.");
                }
                _logger.LogError(ex, "An error occurred while fetching books.");
                return StatusCode(500, "Internal server error while fetching books.");
            }
        }

        [HttpGet("api/[controller]/[action]/{count}")]
        [Authorize]
        public async Task<IActionResult> GetRandomBooks(int count)
        {
            try
            {
                if (count <= 0 || count > 20)
                {
                    return BadRequest("Count must be between 1 and 20.");
                }
                GetRandomBooksQuery query = new GetRandomBooksQuery(count);
                List<BookDTO> books = await _mediator.SendQueryAsync<GetRandomBooksQuery, List<BookDTO>>(query);
                return Json(books);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException)
                {
                    return BadRequest(ex.Message);
                }
                _logger.LogError(ex, "An error occurred while fetching random books.");
                return StatusCode(500, "Internal server error while fetching random books.");
            }
        }

        [HttpGet("api/[controller]/{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            try
            {
                Book? theBook = await _bookRepository.GetByIdAsync(id);
                if (theBook == null)
                {
                    return NotFound("Book not found");
                }

                BookDTO bookDTO = BookProfiling.FromModel(theBook);

                return Json(bookDTO);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Error while fetching book by Id");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpGet("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> GetBookOfTheMonth()
        {
            try
            {
                GetBookOfTheMonthQuery query = new GetBookOfTheMonthQuery();
                BookOfTheMonthDTO data = await _mediator.SendQueryAsync<GetBookOfTheMonthQuery, BookOfTheMonthDTO>(query);
                return Json(data);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException)
                {
                    return BadRequest(ex.Message);
                }
                _logger.LogError(ex, "An error occurred while fetching random books.");
                return StatusCode(500, "Internal server error while fetching random books.");
            }

        }

        [HttpGet("api/[controller]/[action]/{id}")]
        [Authorize]
        public async Task<IActionResult> GetAverageRating(Guid id)
        {
            try
            {
                GetAverageRatingFromBookQuery query = new GetAverageRatingFromBookQuery(id);
                decimal averageRating = await _mediator.SendQueryAsync<GetAverageRatingFromBookQuery, decimal>(query);
                return Json(new { averageRating = averageRating });
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException)
                {
                    return BadRequest(ex.Message);
                }
                _logger.LogError(ex, "An error occurred while fetching average rating for book {BookId}", id);
                return StatusCode(500, "Internal server error while fetching average rating.");
            }

        }
    }
}
