namespace RestaurantManagement.Core.Constants;

/// <summary>Role names used in [Authorize(Roles = ...)]. They match the seeded Roles table.</summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Cashier = "Cashier";
    public const string Chef = "Chef";
    public const string Waiter = "Waiter";
    public const string Customer = "Customer";

    // Handy combinations for controllers
    public const string Management = Admin + "," + Manager;
    public const string Staff = Admin + "," + Manager + "," + Cashier + "," + Chef + "," + Waiter;
    public const string FrontOfHouse = Admin + "," + Manager + "," + Cashier + "," + Waiter;
    public const string Kitchen = Admin + "," + Manager + "," + Chef;
    public const string Billing = Admin + "," + Manager + "," + Cashier;

    public static readonly string[] All = { Admin, Manager, Cashier, Chef, Waiter, Customer };
}
