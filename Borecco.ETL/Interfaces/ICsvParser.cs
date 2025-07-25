using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.Interfaces
{
    public interface ICsvParser<T> where T : class
    {
        IEnumerable<TModel> TransformCsvToModel<TModel>(ClassMap<TModel>? classMap = null);
    }
}
