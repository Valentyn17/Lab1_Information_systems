using System.Diagnostics;
using System.Net.Http.Json;

namespace Lab1.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        IHttpClientFactory httpClientFactory,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var statusCode = 500;

        try
        {
            await _next(context);
            statusCode = context.Response.StatusCode;
        }
        finally
        {
            stopwatch.Stop();

            var log = new
            {
                application = "Matchday",
                timestamp = DateTime.UtcNow,
                method = context.Request.Method,
                path = context.Request.Path.Value,
                status = statusCode,
                durationMs = stopwatch.ElapsedMilliseconds,
                traceId = context.TraceIdentifier,
                level = statusCode switch
                {
                    >= 500 => "Error",
                    >= 400 => "Warning",
                    _ => "Information"
                },
                message = $"{context.Request.Method} " +
                          $"{context.Request.Path} returned {statusCode}"
            };

            try
            {
                var client = _httpClientFactory.CreateClient("Fluentd");

                using var response = await client.PostAsJsonAsync(
                    "matchday", log);

                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to send log to Fluentd");
            }
        }
    }
}