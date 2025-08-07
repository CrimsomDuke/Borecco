using Domain.Models.Authors;
using Domain.Repositories.Authors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Pagination;
using System.Threading.Tasks;

namespace Borecco.Controllers.Authors
{
    public class AuthorController : Controller
    {

        private readonly ILogger<AuthorController> _logger;
        private readonly IAuthorRepository _authorRepository;

        public AuthorController(ILogger<AuthorController> logger, IAuthorRepository authorRepository)
        {
            _logger = logger;
            _authorRepository = authorRepository;
        }

        [HttpPost("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> Search([FromBody] SearchQuery searchQuery)
        {
            try
            {
                PagedBasedResult<Author> authors = await _authorRepository.GetBySearch(searchQuery);
                return Ok(authors);
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching authors.");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }
    }
}
