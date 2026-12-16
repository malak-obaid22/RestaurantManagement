namespace RestaurantManagement.Core.Common;

/// <summary>
/// Shared query string options for every "get all" endpoint:
/// ?search=...&amp;page=1&amp;pageSize=10&amp;sortBy=name&amp;sortDirection=desc
/// Each module adds its own filters by inheriting from this class.
/// </summary>
public class QueryParameters
{
    public const int MaxPageSize = 100;
    private int _page = 1;
    private int _pageSize = 10;

    public string? Search { get; set; }

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 10 : Math.Min(value, MaxPageSize);
    }

    public string? SortBy { get; set; }

    /// <summary>"asc" (default) or "desc".</summary>
    public string? SortDirection { get; set; }

    public bool IsDescending => string.Equals(SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
}
