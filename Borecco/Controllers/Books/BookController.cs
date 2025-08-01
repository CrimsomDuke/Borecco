using Application.Utils.Pagination;
using Domain.Models.Books;
using Domain.Repositories.Books;
using Domain.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Borecco.Controllers.Books
{
    public class BookController : Controller
    {

        private readonly ILogger<BookController> _logger;
        private readonly IBookRepository _bookRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BookController(ILogger<BookController> logger, IBookRepository bookRepository, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("api/[controller]/[action]")]
        //[Authorize]
        public async Task<IActionResult> Search([FromBody] SearchQuery searchQuery)
        {
            try
            {

                searchQuery.PageSize = searchQuery.PageSize <= 100 ? searchQuery.PageSize : 100;

                PagedBasedResult<Book> result = await _bookRepository.GetBySearch(searchQuery);
                if (!result.IsSuccess){
                    return BadRequest(new { error = result.ErrorMessage });
                }

                return Json(result);
            }
            catch(Exception ex)
            {
                if(ex is ArgumentException)
                {
                    return BadRequest("Invalid argument provided while fetching books.");
                }
                _logger.LogError(ex, "An error occurred while fetching books.");
                return StatusCode(500, "Internal server error while fetching books.");
            }
        }

        [HttpGet("api/[controller]/{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            try
            {
                Book? theBook = await _bookRepository.GetByIdAsync(id);
                if(theBook == null)
                {
                    return NotFound("Book not found");
                }

                return Json(theBook);
            }catch(Exception ex)
            {
                _logger.LogInformation(ex, "Error while fetching book by Id");
                return StatusCode(500, "Internal Server Error");
            }
        }

    }
}
