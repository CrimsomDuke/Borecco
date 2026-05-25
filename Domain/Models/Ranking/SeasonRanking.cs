using Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Ranking
{
    public class SeasonRanking
    {
        public Guid Id { get; set; }
        public string SeasonName { get; set; } = string.Empty;
        public Season Season { get; set; }
        public Guid UserId { get; set; }
        public User user { get; set; }
        public int SeasonScore { get; set; }
        public int Position { get; set; }

    }
}
