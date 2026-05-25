using Domain.Models.Ranking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Ranking
{
    public class SeasonRankingDTO
    {
        public Guid Id { get; set; }
        public string SeasonName { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UsernaName { get; set; } = string.Empty;
        public int SeasonScore { get; set; }
        public int Position { get; set; }


        public static SeasonRankingDTO From(SeasonRanking model)
        {
            return new SeasonRankingDTO
            {
                Id = model.Id,
                SeasonName = model.SeasonName,
                UserId = model.UserId,
                UsernaName = model.user.Username,
                SeasonScore = model.SeasonScore,
                Position = model.Position
            };
        }

        public static SeasonRanking ToModel(SeasonRankingDTO dto)
        {
            return new SeasonRanking
            {
                Id = dto.Id,
                SeasonName = dto.SeasonName,
                UserId = dto.UserId,
                SeasonScore = dto.SeasonScore,
                Position = dto.Position
            };
        }
    }

}
