namespace ETMS.Application.Users;

/// <summary>
/// Represents a lightweight user lookup item for assignment scenarios.
/// </summary>
/// <param name="Id">Unique identifier of the user.</param>
/// <param name="Email">Email address of the user.</param>
public sealed record UserLookupResponse(
    Guid Id,
    string Email
);
