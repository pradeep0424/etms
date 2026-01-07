using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ETMS.Application.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ETMS.Infrastructure.Security;

/// <summary>
/// Generates JWT access tokens for authenticated users.
/// </summary>
public sealed class JwtTokenGenerator : IJwtTokenGenerator
{
    private const string JwtSection = "Jwt";

    private readonly string _issuer;
    private readonly string _audience;
    private readonly string _secretKey;
    private readonly int _expiryMinutes;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _issuer = configuration[$"{JwtSection}:Issuer"]
            ?? throw new InvalidOperationException("JWT Issuer is not configured.");

        _audience = configuration[$"{JwtSection}:Audience"]
            ?? throw new InvalidOperationException("JWT Audience is not configured.");

        _secretKey = configuration[$"{JwtSection}:Key"]
            ?? throw new InvalidOperationException("JWT signing key is not configured.");

        _expiryMinutes = int.TryParse(
            configuration[$"{JwtSection}:ExpiryMinutes"],
            out var minutes)
            ? minutes
            : throw new InvalidOperationException("JWT expiry minutes are not configured.");
    }

    /// <inheritdoc />
    public string GenerateToken(
        Guid userId,
        string email,
        IEnumerable<string> roles)
    {
        var claims = BuildClaims(userId, email, roles);

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_secretKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static IEnumerable<Claim> BuildClaims(
        Guid userId,
        string email,
        IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        return claims;
    }
}
