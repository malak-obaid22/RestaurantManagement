using System.Diagnostics;
using System.Security.Claims;

namespace RestaurantManagement.API.Middleware;

/// <summary>Logs one line per request: method, path, status code, time taken and the user id.</summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            watch.Stop();
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
            var status = context.Response.StatusCode;
            var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Information;

            // The query string is left out on purpose so search terms and ids in it are not stored in log files.
            _logger.Log(level, "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs} ms (user {UserId}, trace {TraceId})",
                context.Request.Method, context.Request.Path, status, watch.ElapsedMilliseconds, userId, context.TraceIdentifier);
        }
    }
}
