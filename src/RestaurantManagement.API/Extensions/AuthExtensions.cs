using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Settings;

namespace RestaurantManagement.API.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException("The 'Jwt' section is missing in appsettings.json.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };

                // 401 and 403 use the same response shape as every other error.
                options.Events = new JwtBearerEvents
                {
                    // A token stays valid for 30 minutes, so check the account is still active and has the
                    // same role. A disabled or demoted user loses access at once, not when the token expires.
                    OnTokenValidated = async context =>
                    {
                        var idClaim = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        var roleClaim = context.Principal?.FindFirstValue(ClaimTypes.Role);
                        if (!int.TryParse(idClaim, out var userId))
                        {
                            context.Fail(new AccountChangedException());
                            return;
                        }

                        var uow = context.HttpContext.RequestServices.GetRequiredService<IUnitOfWork>();
                        var current = await uow.Users.Query()
                            .Where(u => u.Id == userId)
                            .Select(u => new { u.IsActive, RoleName = u.Role.Name })
                            .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

                        if (current is null || !current.IsActive || current.RoleName != roleClaim)
                            context.Fail(new AccountChangedException());
                    },
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        var message = context.AuthenticateFailure switch
                        {
                            SecurityTokenExpiredException => "Access token expired. Use /api/auth/refresh to get a new one.",
                            AccountChangedException => "Your account was disabled or its role changed. Please log in again.",
                            _ => "Authentication required. Send a valid Bearer token."
                        };
                        await WriteAsync(context.Response, StatusCodes.Status401Unauthorized, message);
                    },
                    OnForbidden = context =>
                        WriteAsync(context.Response, StatusCodes.Status403Forbidden, "You do not have permission to do this.")
                };
            });

        services.AddAuthorization();
        return services;
    }

    /// <summary>Marks a token whose user was disabled, deleted or given another role.</summary>
    private sealed class AccountChangedException : Exception
    {
        public AccountChangedException() : base("The account behind this token changed.") { }
    }

    private static Task WriteAsync(HttpResponse response, int status, string message)
    {
        response.StatusCode = status;
        response.ContentType = "application/json";
        return response.WriteAsync(JsonSerializer.Serialize(ApiResponse.Fail(message), new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}
