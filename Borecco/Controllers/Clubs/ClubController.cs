using Application.DTOs.Clubs;
using Application.DTOs.User;
using Application.Services.Clubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Pagination;
using System.Security.Claims;

namespace YourProject.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClubController : ControllerBase
    {
        private readonly IClubService _clubService;

        public ClubController(IClubService clubService)
        {
            _clubService = clubService;
        }

        private Guid GetCurrentUserId()
        {
            var idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idString))
            {
                throw new UnauthorizedAccessException("User ID not found in token.");
            }

            if (!Guid.TryParse(idString, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID format.");
            }

            return userId;
        }

        /// <summary>
        /// GET: api/club
        /// List clubs with pagination and search
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<PagedBasedResult<ClubDTO>>> ListClubs(
            [FromQuery] int pageNumber = 0,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var searchQuery = new SearchQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search ?? string.Empty
            };

            var result = await _clubService.ListClubs(searchQuery);
            return Ok(result);
        }

        /// <summary>
        /// GET: api/club/{id}
        /// Get a specific club by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ClubDTO>> GetClubById(Guid id)
        {
            var club = await _clubService.GetClubById(id);
            return Ok(club);
        }

        /// <summary>
        /// POST: api/club
        /// Create a new club
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ClubDTO>> CreateClub([FromBody] CreateClubDTO createClubDTO)
        {
            var currentUserId = GetCurrentUserId();
            createClubDTO.CreatorId = currentUserId;

            var createdClub = await _clubService.CreateClub(createClubDTO);
            return CreatedAtAction(nameof(GetClubById), new { id = createdClub.Id }, createdClub);
        }

        /// <summary>
        /// POST: api/club/{clubId}/join
        /// Join a club
        /// </summary>
        [HttpPost("{clubId}/join")]
        public async Task<ActionResult<ClubDTO>> JoinClub(Guid clubId)
        {
            var currentUserId = GetCurrentUserId();
            var result = await _clubService.JoinClub(clubId, currentUserId);
            return Ok(result);
        }

        /// <summary>
        /// POST: api/club/{clubId}/leave
        /// Leave a club
        /// </summary>
        [HttpPost("{clubId}/leave")]
        public async Task<ActionResult<ClubDTO>> LeaveClub(Guid clubId)
        {
            var currentUserId = GetCurrentUserId();
            var result = await _clubService.LeaveClub(clubId, currentUserId);
            return Ok(result);
        }

        /// <summary>
        /// GET: api/club/top/members
        /// Get top clubs by member count
        /// </summary>
        [HttpGet("top/members")]
        public async Task<ActionResult<PagedBasedResult<ClubDTO>>> GetTopClubs(
            [FromQuery] int limit = 10)
        {
            var result = await _clubService.GetTopClubs(limit);
            return Ok(result);
        }

        /// <summary>
        /// GET: api/club/top/score
        /// Get top clubs by total score
        /// </summary>
        [HttpGet("top/score")]
        public async Task<ActionResult<PagedBasedResult<ClubDTO>>> GetTopClubsByTotalScore(
            [FromQuery] int limit = 10)
        {
            var result = await _clubService.GetTopClubsByTotalScore(limit);
            return Ok(result);
        }

        [HttpGet("{clubId}/am-I-member")]
        public async Task<ActionResult<bool>> IsUserInClub(Guid clubId)
        {
            var currentUserId = GetCurrentUserId();
            var isMember = await _clubService.IsUserInClub(clubId, currentUserId);
            return Ok(isMember);
        }

        [HttpGet("{clubId}/members-ranking")]
        public async Task<ActionResult<PagedBasedResult<UserDTO>>> GetTopClubMembers(
            Guid clubId,
            [FromQuery] int limit = 10)
        {
            var result = await _clubService.GetTopClubMembers(clubId, limit);
            return Ok(result);
        }
    }
}