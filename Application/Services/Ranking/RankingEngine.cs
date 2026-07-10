using Application.DTOs.Ranking;
using Application.Services.Clubs;
using Domain.Models.Ranking;
using Domain.Services.Achievments;
using Domain.UnitOfWork;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Ranking
{
    public class RankingEngine : IRankingEngine
    {

        private readonly ApplicationDbContext _context;
        private readonly IAchievementEngine _achievementEngine;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClubService _clubService;

        public RankingEngine(ApplicationDbContext context, IUnitOfWork unitOfWork, IAchievementEngine achievementEngine, IClubService clubService)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _achievementEngine = achievementEngine;
            _clubService = clubService;
        }

        public async Task<SeasonRankingList> GetCurrentSeasonRankingList(Guid userId, int topN = 15)
        {

            Season? currentSeason = await GetCurrentSeason();
            if (currentSeason == null)
            {
                currentSeason = await StartNewSeason("Season 1 Baby");
            }

            int row_number = 0;

            IQueryable<SeasonRanking> queryable = _context.Users
                .OrderByDescending(u => u.Score)
                .Select(u => new SeasonRanking
                {
                    Id = Guid.Empty,
                    UserId = u.Id,
                    user = u,
                    SeasonName = currentSeason.SeasonName,
                    Season = currentSeason,
                    SeasonScore = u.Score,
                });

            int totalCount = await queryable.CountAsync();
            List<SeasonRanking> list = await queryable
                .Take(topN)
                .ToListAsync();

            list.ForEach(r => r.Position = ++row_number);

            //To dtos
            List<SeasonRankingDTO> seasonRankingDTOs = list.Select(SeasonRankingDTO.From).ToList();
            SeasonRanking? currentUserRanking = list.FirstOrDefault(r => r.UserId == userId);

            SeasonRankingList seasonRankingList = new SeasonRankingList
            {
                Items = seasonRankingDTOs,
                CurrentUserRanking = currentUserRanking != null ? SeasonRankingDTO.From(currentUserRanking) : null,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = topN
            };

            return seasonRankingList;
        }

        public async Task<Season?> GetCurrentSeason()
        {
            Season? currentSeason = await _context.Seasons.FirstOrDefaultAsync(s => s.Finished == false);
            return currentSeason;
        }

        public async Task<SeasonRankingList> GetPreviousSeasonRankingList(string seasonName, Guid userId, int topN = 15)
        {

            SeasonRankingList seasonRankingList = new SeasonRankingList();

            IQueryable<SeasonRanking> queryable = _context.SeasonRankings
                .Include(sr => sr.user)
                .Where(sr => sr.SeasonName == seasonName);

            seasonRankingList.TotalCount = await queryable.CountAsync();
            seasonRankingList.Items = await queryable
                .OrderBy(sr => sr.Position)
                .Select(sr => SeasonRankingDTO.From(sr))
                .Take(topN)
                .ToListAsync();

            int row_number = 0;
            seasonRankingList.Items.ForEach(r => r.Position = ++row_number);

            return seasonRankingList;
        }

        public async Task<Season> StartNewSeason(string newSeasonName)
        {
            Season? currentSeason = await GetCurrentSeason();
            if (currentSeason == null)
            {
                currentSeason = new Season
                {
                    SeasonName = newSeasonName,
                    Finished = false
                };
                await _context.Seasons.AddAsync(currentSeason);
                await _unitOfWork.Commit();

                return currentSeason;
            }

            //Store last season ranking
            SeasonRankingList currentSeasonRanking = await GetCurrentSeasonRankingList(Guid.Empty, int.MaxValue);
            List<SeasonRanking> seasonRankingList = currentSeasonRanking.Items
                .Select(r => SeasonRankingDTO.ToModel(r)).ToList();

            await _context.SeasonRankings.AddRangeAsync(seasonRankingList);

            //Reset user scores
            await _context.Users.ForEachAsync(u => u.Score = 0);

            //Finish current season
            currentSeason.Finished = true;

            //Set achievements for Club with the best score
            await SetAchievementsForBestClub(currentSeason.SeasonName);
            await SetAchievementToTop1User(currentSeason.SeasonName);

            //Start new season
            currentSeason = new Season
            {
                SeasonName = newSeasonName,
                Finished = false
            };
            await _context.Seasons.AddAsync(currentSeason);
            await _unitOfWork.Commit();

            return currentSeason;
        }

        public async Task<List<Season>> GetSeasons()
        {
            return await _context.Seasons.OrderByDescending(s => s.Finished).ToListAsync();
        }

        private async Task SetAchievementsForBestClub(string seasonName)
        {
            var bestClub = await _clubService.GetTopClubsByTotalScore(1);
            if (bestClub.Items.Count <= 0)
            {
                throw new Exception("No clubs found");
            }

            List<Guid> userIds = await _context.Users
                .Where(u => u.ClubId == bestClub.Items[0].Id)
                .Select(u => u.Id)
                .ToListAsync();

            await _achievementEngine.SetAchievementToUsersWinningTheSeason(userIds, seasonName);
        }

        public async Task SetAchievementToTop1User(string seasonName)
        {
            var topUser = await _context.Users.OrderByDescending(u => u.Score).FirstOrDefaultAsync();
            if (topUser == null)
            {
                throw new Exception("No users found");
            }
            await _achievementEngine.SetAbsoluteMasterSeasonAchievement(topUser.Id, seasonName);
        }
    }
}
