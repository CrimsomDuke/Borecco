using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Utils.Pagination
{
    public class SearchQuery
    {
        public string? Search { get; set; } = "";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public SearchQuery()
        {
            Search = string.Empty;
        }
    }
}
