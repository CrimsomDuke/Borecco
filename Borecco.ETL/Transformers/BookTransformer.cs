using Borecco.ETL.DTOs;
using Borecco.ETL.Interfaces;
using Borecco.ETL.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.Transformers
{
    public class BookTransformer : IBookTransformer
    {

        private readonly CsvParser<BooksDatasetCsvDTO> _csvTransformer;
        private readonly ILogger<BookTransformer> _logger;

        public BookTransformer(
            CsvParser<BooksDatasetCsvDTO> csvTransformer,
            ILogger<BookTransformer> logger
        )
        {
            _csvTransformer = csvTransformer;
            _logger = logger;
        }

        public List<BooksDatasetCsvDTO> TransformBooksCsvToModel()
        {
            try
            {
                _logger.LogInformation("Starting transformation of books CSV to model.");
                IEnumerable<BooksDatasetCsvDTO> books = _csvTransformer.TransformCsvToModel<BooksDatasetCsvDTO>();

                _logger.LogInformation("Successfully transformed books CSV to model.");

                int batchSize = 500;

                foreach(var batch in books.Chunk(batchSize))
                {
                    Console.WriteLine($"Processing batch of {batch.Count()} books.");
                }

                return books.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while transforming books CSV to model.");
                throw;
            }
        }

    }
}
