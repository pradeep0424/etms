using Microsoft.Extensions.Primitives;

namespace ETMS.Api.Middleware;

/// <summary>
/// Ensures every request has a correlation ID for distributed tracing.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = GetOrCreateCorrelationId(context);

        // Store for downstream usage (logging, services, etc.)
        context.Items[HeaderName] = correlationId;

        // Return correlation id to client
        context.Response.Headers[HeaderName] = correlationId;

        await _next(context);
    }

    private static string GetOrCreateCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out StringValues values) &&
            !StringValues.IsNullOrEmpty(values))
        {
            return values.ToString();
        }

        return Guid.NewGuid().ToString();
    }
}
