namespace ETMS.Application.Common.Interfaces;

/// <summary>
/// Provides information about the currently authenticated user.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the unique identifier of the current user.
    /// Returns <see cref="Guid.Empty"/> when the user is not authenticated.
    /// </summary>
    Guid UserId { get; }

    /// <summary>
    /// Indicates whether the current request is authenticated.
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Indicates whether the current user has the "User" role.
    /// </summary>
    bool IsNormalUser { get; }
}
