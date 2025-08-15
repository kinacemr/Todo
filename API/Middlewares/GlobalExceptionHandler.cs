using Microsoft.AspNetCore.Diagnostics;

namespace API.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync( HttpContext httpContext,
                Exception exception,CancellationToken cancellationToken)
    {
        
        string errorMessage = $"There was a error. Error message : {exception.Message}";
        _logger.LogError(exception, errorMessage);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(new
        {
            Title = "Server error",
            Status = httpContext.Response.StatusCode,
            Message = errorMessage,
            ExceptionMessage = exception.Message
        });

        return true;
    }
}
