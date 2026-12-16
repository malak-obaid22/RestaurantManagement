using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.API.Extensions;
using RestaurantManagement.API.Middleware;
using RestaurantManagement.API.Services;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.DataAccess;
using RestaurantManagement.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Logging: Serilog reads its sinks (console + daily file) from appsettings.json.
builder.Host.UseSerilog((context, logger) => logger.ReadFrom.Configuration(context.Configuration));

// Layers (each project registers its own services).
builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(o =>
    {
        // Validation errors use the same { success, message, errors } shape.
        o.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(err =>
                    string.IsNullOrEmpty(e.Key) ? err.ErrorMessage : $"{e.Key}: {err.ErrorMessage}"))
                .ToList();
            return new BadRequestObjectResult(ApiResponse.Fail("Validation failed.", errors));
        };
    });

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerWithJwt();

var app = builder.Build();

if (!app.Environment.IsDevelopment() &&
    (app.Configuration["Jwt:Key"] ?? string.Empty).StartsWith("CHANGE-THIS", StringComparison.Ordinal))
{
    throw new InvalidOperationException(
        "Jwt:Key still has the development placeholder. Set a private key (user-secrets or an environment variable) before running outside Development.");
}

// Request logging is the outer layer so it records the status code the exception middleware sets.
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "Restaurant Management API v1");
        o.DocumentTitle = "Restaurant Management API";
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Unknown routes also get the standard shape.
app.MapFallback(context =>
{
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    return context.Response.WriteAsJsonAsync(ApiResponse.Fail($"No endpoint matches {context.Request.Method} {context.Request.Path}."));
});

try
{
    // Apply migrations (and seed data) at start-up when enabled in appsettings.json.
    if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        Log.Information("Database is up to date");
    }

    Log.Information("Starting Restaurant Management API");
    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "The API stopped because of an error at start-up");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

public partial class Program { }
