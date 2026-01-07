namespace ETMS.Application.Auth;

/// <summary>
/// Generates JSON Web Tokens (JWT) for authenticated users.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Generates a signed JWT for the specified user.
    /// </summary>
    /// <param name="userId">Unique identifier of the user.</param>
    /// <param name="email">User email address (used as a claim).</param>
    /// <param name="roles">Collection of role names assigned to the user.</param>
    /// <returns>Signed JWT as a string.</returns>
    string GenerateToken(
        Guid userId,
        string email,
        IEnumerable<string> roles);
}
