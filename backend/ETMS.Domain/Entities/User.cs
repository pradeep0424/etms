namespace ETMS.Domain.Entities;

/// <summary>
/// Represents an application user.
/// </summary>
public class User
{
    /// <summary>
    /// Primary key of the user.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Email address of the user (unique).
    /// </summary>
    public string Email { get; protected set; } = string.Empty;

    /// <summary>
    /// Hashed password (never store plain text passwords).
    /// </summary>
    public string PasswordHash { get; protected set; } = string.Empty;

    /// <summary>
    /// Indicates whether the user is active.
    /// </summary>
    public bool IsActive { get; protected set; }

    /// <summary>
    /// Roles assigned to the user.
    /// </summary>
    public ICollection<UserRole> UserRoles { get; protected set; } = new List<UserRole>();

    // EF Core constructor
    protected User() { }

    public User(
        Guid id,
        string email,
        string passwordHash,
        bool isActive = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        IsActive = isActive;
    }

}
