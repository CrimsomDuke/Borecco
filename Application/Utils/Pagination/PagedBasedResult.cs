using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Utils.Pagination
{
    public class PagedBasedResult<T> where T : class
    {
        public string SearchTerm { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; } = 0;
        public string? ErrorMessage { get; set; } = null;
        public bool IsSuccess { get; set; } = true;

        public List<T> items { get; set; } = new List<T>();

        public PagedBasedResult()
        {
            items = new List<T>();
        }

        public PagedBasedResult(string searchTerm, int pageNumber, int pageSize, int totalCount, List<T> items)
        {
            SearchTerm = searchTerm;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
            this.items = items;
        }
    }
}
