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
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
