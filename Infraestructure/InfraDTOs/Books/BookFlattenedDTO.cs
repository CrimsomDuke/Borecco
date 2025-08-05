using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.InfraDTOs.Books
{
    public class BookFlattenedDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public float NumberOfPages { get; set; } = 0;
        public string AuthorsNames { get; set; }
        public string CategoriesNames { get; set; }
    }
}
