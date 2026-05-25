using Domain.Models.Ranking;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Ranking
{
    public class SeasonRankingList : PagedBasedResult<SeasonRankingDTO>
    {
        public SeasonRankingDTO? CurrentUserRanking { get; set; }
    }
}
