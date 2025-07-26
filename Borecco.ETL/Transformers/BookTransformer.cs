using Borecco.ETL.DTOs;
using Borecco.ETL.Interfaces;
using Borecco.ETL.Services;
using Domain.Models.Books;
using Domain.Repositories.Books;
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
        private readonly IBookRepository _bookRepository;

        public BookTransformer(
            CsvParser<BooksDatasetCsvDTO> csvTransformer,
            ILogger<BookTransformer> logger,
            IBookRepository bookRepository
        )
        {
            _csvTransformer = csvTransformer;
            _logger = logger;
            _bookRepository = bookRepository;
        }

        public List<BooksDatasetCsvDTO> LoadCsvBooksToDb()
        {
            try
            {
                _logger.LogInformation("Starting transformation of books CSV to model.");
                IEnumerable<BooksDatasetCsvDTO> books = _csvTransformer.TransformCsvToModel<BooksDatasetCsvDTO>();

                _logger.LogInformation("Successfully transformed books CSV to model.");

                int batchSize = 500;

                foreach(var batch in books.Chunk(batchSize))
                {
                    for(int i = 0; i < batch.Count(); i++)
                    {
                        var bookCsvDto = batch[i];

                    }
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
