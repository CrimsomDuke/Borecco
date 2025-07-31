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

        [HttpGet("api/[controller]/[action]")]
        //[Authorize]
        public async Task<IActionResult> Index()
        {
            try
            {
                List<Book> books = await _bookRepository.GetAllAsync();
                return Json(books);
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
    }
}
