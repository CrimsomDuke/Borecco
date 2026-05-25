using Application.DTOs.Ranking;
using Domain.Models.Ranking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Ranking
{
    public interface IRankingEngine
    {
        public Task<Season?> GetCurrentSeason();
        public Task<Season> StartNewSeason(string newSeasonName);
        public Task<SeasonRankingList> GetCurrentSeasonRankingList(Guid currentUserId, int topN);
        public Task<SeasonRankingList> GetPreviousSeasonRankingList(string seasonName, Guid currentUserId, int topN);
        public Task<List<Season>> GetSeasons(); 
    }
}
