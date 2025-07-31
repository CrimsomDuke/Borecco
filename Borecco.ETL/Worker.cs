using Borecco.ETL.Interfaces;
using Infraestructure.Context;

namespace Borecco.ETL
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public Worker(ILogger<Worker> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                using(var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var bookTransformer = scope.ServiceProvider.GetRequiredService<IBookTransformer>();

                    await bookTransformer.LoadCsvBooksToDb();
                    _logger.LogInformation("CSV to DB transformation started.");
                }
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
