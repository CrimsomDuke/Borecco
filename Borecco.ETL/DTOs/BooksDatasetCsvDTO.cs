using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.DTOs
{
    public class BooksDatasetCsvDTO
    {
        public string Isbn10 { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string Categories { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Published_year { get; set; } = string.Empty;
        public string Num_pages { get; set; } = string.Empty;
    }
}
