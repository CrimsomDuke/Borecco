using Microsoft.AspNetCore.Diagnostics;

namespace Borecco.Handler
{
    public class GlobalExceptionHandler : IExceptionHandler
    {

        private readonly ILogger _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Unhandled error: {Message}", exception.Message);
            var (status, title) = exception switch
            {
                ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request"),
                _ => (StatusCodes.Status500InternalServerError, "Server Error")
            };

            var errorResponse = new ErrorResponse
            {
                Status = status,
                Error = exception.Message,
                Message = exception.Message,
                Title = title,
                Detail = exception.StackTrace ?? string.Empty,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = errorResponse.Status;
            await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
            return true; // Mark as handled
        }
    }

    public class ErrorResponse
    {
        public int Status { get; set; }

        // I think in my frontend I sometimse use .error and sometimes .message, so I want to support both
        // Don0t care about redundancy
        public string Error { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Detail { get; set; }
        public string Instance { get; set; }
    }
}
