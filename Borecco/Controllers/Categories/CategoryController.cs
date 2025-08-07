using Domain.Models.Categories;
using Domain.Repositories.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Pagination;

namespace Borecco.Controllers.Categories
{
    public class CategoryController : Controller
    {

        private readonly ICategoryRepository _catgoryRepository;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryRepository authorRepository, ILogger<CategoryController> logger)
        {
            _catgoryRepository = authorRepository;
            _logger = logger;
        }

        [HttpPost("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> Search([FromBody] SearchQuery searchQuery)
        {
            try
            {
                PagedBasedResult<Category> authors = await _catgoryRepository.GetBySearch(searchQuery);
                return Ok(authors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching authors.");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }
    }
}
