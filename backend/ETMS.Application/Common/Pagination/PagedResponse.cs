namespace ETMS.Application.Common.Pagination;

/// <summary>
/// Represents a paginated response.
/// </summary>
/// <typeparam name="T">Type of items in the page.</typeparam>
/// <param name="Items">Read-only list of items for the current page.</param>
/// <param name="TotalCount">Total number of items available.</param>
/// <param name="PageNumber">Current page number (1-based).</param>
/// <param name="PageSize">Number of items per page.</param>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
);
