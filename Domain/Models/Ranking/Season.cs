using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Ranking
{
    public class Season
    {
        [Key]
        public string SeasonName { get; set; }
        public bool Finished { get; set; } = false;
    }
}
