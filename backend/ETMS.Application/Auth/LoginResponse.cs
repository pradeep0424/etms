namespace ETMS.Application.Auth;

/// <summary>
/// Response returned after a successful authentication.
/// </summary>
/// <param name="Token">JWT access token.</param>
public sealed record LoginResponse(string Token);
