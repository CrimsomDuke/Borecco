using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Filtering.Books
{
    public class BookRecommendationPreferences
    {
        public List<Guid> CategoriesIds { get; set; }
        public List<Guid> AuthorsGuids { get; set; }

        public BookRecommendationPreferences() { 
            CategoriesIds = new List<Guid>();
            AuthorsGuids = new List<Guid>();
        }
    }
}
