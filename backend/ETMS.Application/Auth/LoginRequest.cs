using System.ComponentModel.DataAnnotations;

namespace ETMS.Application.Auth;

/// <summary>
/// Request payload for user login.
/// </summary>
public sealed record LoginRequest(
    [Required, EmailAddress]
    string Email,

    [Required, MinLength(6)]
    string Password
);
