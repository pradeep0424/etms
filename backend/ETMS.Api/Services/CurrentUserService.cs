using ETMS.Application.Common.Interfaces;
using System.Security.Claims;

namespace ETMS.Api.Services;

/// <summary>
/// Provides access to the currently authenticated user context.
/// </summary>
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    /// <summary>
    /// Gets the current user's identifier.
    /// Returns Guid.Empty when unauthenticated or invalid.
    /// </summary>
    public Guid UserId
    {
        get
        {
            var userIdClaim = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userIdClaim, out var id)
                ? id
                : Guid.Empty;
        }
    }

    /// <summary>
    /// Indicates whether the current request is authenticated.
    /// </summary>
    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;

    /// <summary>
    /// Indicates whether the current user has the "User" role.
    /// </summary>
    public bool IsNormalUser =>
        User?.IsInRole("User") ?? false;
}
