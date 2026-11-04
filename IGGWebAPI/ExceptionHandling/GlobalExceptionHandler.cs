
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace IGGWebAPI.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }


    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, message) = exception switch
        {
            // SQL duplicate key errors
            SqlException sqlEx when sqlEx.Number == 2601 || sqlEx.Number == 2627 =>
                (409, "Conflict", "A record with the same unique value already exists."),

            // Business validation / repository duplicate errors
            InvalidOperationException =>
                (409, "Conflict", exception.Message),

            ArgumentException =>
                (400, "Bad Request", "The request contains invalid arguments."),

            KeyNotFoundException =>
                (404, "Not Found", "The requested resource was not found."),

            UnauthorizedAccessException =>
                (403, "Forbidden", "You do not have permission to perform this operation."),

            TimeoutException =>
                (503, "Service Unavailable", "The operation timed out."),

            OperationCanceledException
                when context.RequestAborted.IsCancellationRequested =>
                (499, "Client Closed Request", "The client cancelled the request."),

            _ =>
                (500, "Internal Server Error",
                    "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Request failed. TraceId: {TraceId}",
                context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Request rejected with status {StatusCode}. TraceId: {TraceId}",
                statusCode,
                context.TraceIdentifier);
        }

        if (context.Response.HasStarted)
        {
            return false;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = _environment.IsDevelopment()
                ? message
                : statusCode >= 500
                    ? message
                    : message,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(
            problem,
            cancellationToken);

        return true;
    }

}
