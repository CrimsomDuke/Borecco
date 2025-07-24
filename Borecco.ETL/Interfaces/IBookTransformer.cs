using Borecco.ETL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.Interfaces
{
    public interface IBookTransformer
    {
        public IEnumerable<BooksDatasetCsvDTO> TransformBooksCsvToModel();
    }
}
