namespace RestaurantManagement.Core.Settings;

/// <summary>Bound from the "Restaurant" section of appsettings.json.</summary>
public class RestaurantSettings
{
    public const string SectionName = "Restaurant";

    public string Name { get; set; } = "Restaurant";
    public string Currency { get; set; } = "ILS";
    public decimal TaxRate { get; set; } = 0.16m;
    public int ReservationSlotMinutes { get; set; } = 120;
    public int LoyaltyPointsPerCurrencyUnit { get; set; } = 1;
}
