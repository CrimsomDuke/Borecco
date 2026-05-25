using Application.DTOs.Ranking;
using Application.Services.Ranking;
using Domain.Models.Ranking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Borecco.Controllers.Ranking
{

    [ApiController]
    [Route("api/[controller]/[action]")]
    public class RankingController : Controller
    {

        private readonly IRankingEngine _rankingEngine;

        public RankingController(IRankingEngine rankingEngine)
        {
            _rankingEngine = rankingEngine;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> StartNewSeason(string newSeasonName)
        {
            Season? season = await _rankingEngine.StartNewSeason(newSeasonName);
            return Ok(season);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetCurrentSeasonRanking(int topN = 15)
        {
            string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
            Guid userId = Guid.Parse(idString);
            if (userId == Guid.Empty)
            {
                return BadRequest("User ID is missing or invalid.");
            }

            SeasonRankingList seasonRankingList = await _rankingEngine.GetCurrentSeasonRankingList(userId, topN);
            return Ok(seasonRankingList);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPreviousSeasonRanking(string seasonName, int topN = 15)
        {
            string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
            Guid userId = Guid.Parse(idString);
            if (userId == Guid.Empty)
            {
                return BadRequest("User ID is missing or invalid.");
            }
            SeasonRankingList seasonRankingList = await _rankingEngine.GetPreviousSeasonRankingList(seasonName, userId, topN);
            return Ok(seasonRankingList);
        }

        [HttpGet]
        public async Task<IActionResult> GetSeasons()
        {
            List<Season> list = await _rankingEngine.GetSeasons();
            return Ok(list);
        }
    }
}
