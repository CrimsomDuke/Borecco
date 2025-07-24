using Borecco.ETL.Interfaces;

namespace Borecco.ETL
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IBookTransformer _bookTransformer;

        public Worker(ILogger<Worker> logger, IBookTransformer bookTransformer)
        {
            _logger = logger;
            _bookTransformer = bookTransformer;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                var books = _bookTransformer.TransformBooksCsvToModel().ToList();
                foreach(var book in books)
                {
                    Console.WriteLine($"Book ID: {book.Isbn10}, Title: {book.Title}, Author: {book.Authors}");
                }
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
