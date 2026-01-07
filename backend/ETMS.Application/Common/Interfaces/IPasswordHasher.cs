namespace ETMS.Application.Common.Interfaces;

/// <summary>
/// Provides password hashing and verification functionality.
/// </summary>
/// <remarks>
/// Implementations must use a secure, one-way hashing algorithm
/// with salt (e.g., PBKDF2, bcrypt, or Argon2).
/// </remarks>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a plain-text password.
    /// </summary>
    /// <param name="password">The plain-text password.</param>
    /// <returns>Hashed password including salt.</returns>
    string Hash(string password);

    /// <summary>
    /// Verifies a plain-text password against a stored hash.
    /// </summary>
    /// <param name="password">The plain-text password.</param>
    /// <param name="passwordHash">The stored password hash.</param>
    /// <returns><c>true</c> if the password matches the hash; otherwise <c>false</c>.</returns>
    bool Verify(string password, string passwordHash);
}
