using System.Diagnostics;
using System.Text.Json;

namespace VisionTech.Api.Middleware;

/// <summary>
/// Middleware for logging HTTP requests with structured logging
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = Stopwatch.GetTimestamp();
        
        // Read request body (but don't consume it)
        string? requestBody = null;
        if (context.Request.ContentLength > 0 && 
            context.Request.ContentLength <= 10_000) // Only log small requests
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        // Capture response body (but don't consume it)
        string? responseBody = null;
        var originalBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await _next(context);
            
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            responseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
            await responseBodyStream.CopyToAsync(originalBodyStream);
        }

        var elapsedMs = (Stopwatch.GetTimestamp() - startTime) / (double)Stopwatch.Frequency * 1000;

        _logger.LogInformation("{Method} {Path} {StatusCode} {ElapsedMs}ms {@RequestCorrelation}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            elapsedMs,
            new
            {
                CorrelationId = context.TraceIdentifier,
                QueryString = context.Request.QueryString.ToString(),
                RequestBody = requestBody,
                ResponseBody = responseBody?.Length > 1000 ? responseBody[..1000] : responseBody,
                ElapsedMs = elapsedMs
            });
    }
}

// Extension method
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}
