using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task LogoutAsync(string refreshToken, CancellationToken ct = default);
    Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default);
}

public interface IRoleService : ICrudService<RoleDto, CreateRoleDto, UpdateRoleDto, RoleQuery> { }
public interface IUserService : ICrudService<UserDto, CreateUserDto, UpdateUserDto, UserQuery> { }
public interface IEmployeeService : ICrudService<EmployeeDto, CreateEmployeeDto, UpdateEmployeeDto, EmployeeQuery> { }
public interface ICustomerService : ICrudService<CustomerDto, CreateCustomerDto, UpdateCustomerDto, CustomerQuery> { }
public interface ICategoryService : ICrudService<CategoryDto, CreateCategoryDto, UpdateCategoryDto, CategoryQuery> { }
public interface IMenuItemService : ICrudService<MenuItemDto, CreateMenuItemDto, UpdateMenuItemDto, MenuItemQuery> { }
public interface IIngredientService : ICrudService<IngredientDto, CreateIngredientDto, UpdateIngredientDto, IngredientQuery> { }
public interface ISupplierService : ICrudService<SupplierDto, CreateSupplierDto, UpdateSupplierDto, SupplierQuery> { }
public interface IDiningTableService : ICrudService<DiningTableDto, CreateDiningTableDto, UpdateDiningTableDto, DiningTableQuery> { }
public interface IReservationService : ICrudService<ReservationDto, CreateReservationDto, UpdateReservationDto, ReservationQuery> { }
public interface IPaymentService : ICrudService<PaymentDto, CreatePaymentDto, UpdatePaymentDto, PaymentQuery> { }

public interface IOrderService : ICrudService<OrderDto, CreateOrderDto, UpdateOrderDto, OrderQuery>
{
    Task<OrderDto> UpdateStatusAsync(int id, OrderStatus status, CancellationToken ct = default);
}
