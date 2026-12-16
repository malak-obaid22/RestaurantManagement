using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Core.Settings;
using RestaurantManagement.Infrastructure.Auth;
using RestaurantManagement.Infrastructure.Services;

namespace RestaurantManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .Validate(j => !string.IsNullOrWhiteSpace(j.Issuer) && !string.IsNullOrWhiteSpace(j.Audience),
                "Jwt:Issuer and Jwt:Audience are required.")
            .Validate(j => j.Key.Length >= 32, "Jwt:Key must be at least 32 characters.")
            .ValidateOnStart();

        services.AddOptions<RestaurantSettings>()
            .Bind(configuration.GetSection(RestaurantSettings.SectionName))
            .Validate(r => r.TaxRate is >= 0 and < 1, "Restaurant:TaxRate must be between 0 and 1.")
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        services.AddSingleton<ITokenService, TokenService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IMenuItemService, MenuItemService>();
        services.AddScoped<IIngredientService, IngredientService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IDiningTableService, DiningTableService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}
