using FluentValidation;
using System.Net;
using System.Text.Json;

namespace ETMS.Api.Middleware;

/// <summary>
/// Global exception handling middleware that converts exceptions
/// into consistent HTTP error responses.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private const string CorrelationIdKey = "X-Correlation-Id";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await WriteErrorAsync(
                context,
                HttpStatusCode.BadRequest,
                ex.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    message = e.ErrorMessage
                }));
        }
        catch (InvalidOperationException ex)
        {
            await WriteErrorAsync(
                context,
                HttpStatusCode.NotFound,
                ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            await WriteErrorAsync(
                context,
                HttpStatusCode.Unauthorized,
                "Unauthorized");
        }
        catch (Exception ex)
        {
            var correlationId = context.Items.TryGetValue(
                CorrelationIdKey,
                out var value)
                ? value
                : "N/A";

            _logger.LogError(
                ex,
                "Unhandled exception. CorrelationId: {CorrelationId}",
                correlationId);

            await WriteErrorAsync(
                context,
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred");
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        object error)
    {
        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse(
            context.Response.StatusCode,
            error);

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }

    private sealed record ErrorResponse(
        int Status,
        object Error);
}
