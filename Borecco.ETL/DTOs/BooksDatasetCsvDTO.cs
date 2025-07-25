using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.DTOs
{
    public class BooksDatasetCsvDTO
    {
        public string isbn10 { get; set; } = string.Empty;
        public string title { get; set; } = string.Empty;
        public string authors { get; set; } = string.Empty;
        public string categories { get; set; } = string.Empty;
        public string thumbnail { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public int published_year { get; set; } 
        public int num_pages { get; set; }
    }
}
