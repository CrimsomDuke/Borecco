using Borecco.ETL.Configuration;
using CsvHelper.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.Services
{
    public class CsvParser<T> where T : class
    {

        private IOptions<FilePathsConfiguration> _filePathsConfiguration;
        private ILogger<CsvParser<T>> _logger;
        private CsvConfiguration _config;

        public CsvParser(
            IOptions<FilePathsConfiguration> filePathsConfiguration,
            ILogger<CsvParser<T>> logger
        )
        {

            _filePathsConfiguration = filePathsConfiguration;
            _logger = logger;

            _config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
            {
                NewLine = Environment.NewLine,
                Delimiter = ",",
                HasHeaderRecord = true,
                IgnoreBlankLines = true,
                PrepareHeaderForMatch = args => args.Header.ToLower()
            };
        }

        public IEnumerable<TModel> TransformCsvToModel<TModel>(
            string fileNameInConfig,
            ClassMap<TModel>? classMap = null
        )
        {
            try
            {
                IEnumerable<TModel> records;

                using (var reader = new StreamReader(_filePathsConfiguration.Value.BookDatasetPath))
                {
                    using (var csv = new CsvHelper.CsvReader(reader, _config))
                    {
                        if(classMap != null)
                        {
                            csv.Context.RegisterClassMap(classMap);
                        }
                        records = csv.GetRecords<TModel>();
                    }

                    reader.Close();
                }

                _logger.LogInformation("CSV file {FileName} transformed to model {ModelType} successfully", fileNameInConfig, typeof(TModel).Name);
                return records;
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Error while transforming CSV to model");
                throw;
            }
        }

    }
}
