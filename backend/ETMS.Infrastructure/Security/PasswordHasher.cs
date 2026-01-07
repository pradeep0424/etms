using ETMS.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ETMS.Infrastructure.Security;

/// <summary>
/// Provides secure password hashing and verification using ASP.NET Core Identity.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _hasher = new();

    /// <inheritdoc />
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        return _hasher.HashPassword(user: null, password);
    }

    /// <inheritdoc />
    public bool Verify(string password, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return _hasher.VerifyHashedPassword(
            user: null,
            hashedPassword: passwordHash,
            providedPassword: password)
            is PasswordVerificationResult.Success
               or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
