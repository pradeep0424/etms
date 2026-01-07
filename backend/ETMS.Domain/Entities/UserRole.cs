namespace ETMS.Domain.Entities;

/// <summary>
/// Represents the association between a user and a role.
/// </summary>
public class UserRole
{
    /// <summary>
    /// Identifier of the user.
    /// </summary>
    public Guid UserId { get; protected set; }

    /// <summary>
    /// Navigation property for the user.
    /// </summary>
    public User User { get; protected set; } = null!;

    /// <summary>
    /// Identifier of the role.
    /// </summary>
    public int RoleId { get; protected set; }

    /// <summary>
    /// Navigation property for the role.
    /// </summary>
    public Role Role { get; protected set; } = null!;

    // EF Core constructor
    protected UserRole() { }

    public UserRole(Guid userId, int roleId)
    {
        UserId = userId;
        RoleId = roleId;
    }
}
