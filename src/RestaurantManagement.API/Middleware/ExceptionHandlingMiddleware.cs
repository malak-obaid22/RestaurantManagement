using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Exceptions;

namespace RestaurantManagement.API.Middleware;

/// <summary>
/// Catches every exception and returns the standard response:
/// { "success": false, "message": "...", "errors": [] }
/// Expected errors (AppException) keep their status code; anything else is logged and returns 500.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        int status;
        ApiResponse body;

        switch (ex)
        {
            case AppException app:
                status = app.StatusCode;
                body = ApiResponse.Fail(app.Message, app.Errors);
                _logger.LogWarning("Handled error {StatusCode} on {Method} {Path}: {Message}",
                    status, context.Request.Method, context.Request.Path, app.Message);
                break;

            case DbUpdateConcurrencyException:
                status = StatusCodes.Status409Conflict;
                body = ApiResponse.Fail("This record was changed by someone else at the same time. Reload it and try again.");
                _logger.LogWarning("Concurrency conflict on {Method} {Path}", context.Request.Method, context.Request.Path);
                break;

            case DbUpdateException db:
                // Unique index, foreign key or check constraint rejected by SQL Server.
                status = StatusCodes.Status409Conflict;
                body = ApiResponse.Fail("The change conflicts with existing data.",
                    _env.IsDevelopment() ? new[] { db.InnerException?.Message ?? db.Message } : null);
                _logger.LogError(db, "Database update failed on {Method} {Path}", context.Request.Method, context.Request.Path);
                break;

            case OperationCanceledException when context.RequestAborted.IsCancellationRequested:
                _logger.LogInformation("Request cancelled by the client: {Method} {Path}", context.Request.Method, context.Request.Path);
                return;

            default:
                status = StatusCodes.Status500InternalServerError;
                body = ApiResponse.Fail("Something went wrong.",
                    _env.IsDevelopment() ? new[] { ex.Message } : null);
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
                break;
        }

        if (context.Response.HasStarted)
        {
            _logger.LogWarning("The response had already started; the error body could not be written.");
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        context.Response.Headers["X-Trace-Id"] = context.TraceIdentifier;
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }
}
