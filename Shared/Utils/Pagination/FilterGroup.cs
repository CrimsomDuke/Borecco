using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Utils.Pagination
{
    public class FilterGroup<T> where T : class
    {
        private List<T> IncludedItems { get; set; } = new List<T>();
        public List<T> ExcludedItems { get; set; } = new List<T>();

        public FilterGroup()
        {
            IncludedItems = new List<T>();
            ExcludedItems = new List<T>();
        }
    }
}
