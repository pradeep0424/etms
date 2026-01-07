using System.ComponentModel.DataAnnotations;

namespace ETMS.Application.Common.Pagination;

/// <summary>
/// Represents pagination parameters for a paged query.
/// </summary>
/// <param name="PageNumber">
/// Page number to retrieve (1-based).
/// </param>
/// <param name="PageSize">
/// Number of items per page.
/// </param>
public sealed record PagedRequest(
    [Range(1, int.MaxValue)]
    int PageNumber = 1,

    [Range(1, 100)]
    int PageSize = 10
);
