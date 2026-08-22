using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StayEasy.Identity.API;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) => _logger = logger;

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Unhandled exception: {Message}", context.Exception.Message);

        var (status, message) = context.Exception switch
        {
            KeyNotFoundException ex     => (404, ex.Message),
            UnauthorizedAccessException ex => (401, ex.Message),
            InvalidOperationException ex => (400, ex.Message),
            ArgumentException ex        => (400, ex.Message),
            _                           => (500, "An unexpected error occurred.")
        };

        var response = new
        {
            status,
            message
        };

        context.Result = new ObjectResult(response) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
