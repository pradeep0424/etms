namespace ETMS.Domain.Entities;

/// <summary>
/// Represents a security role assigned to users.
/// </summary>
public class Role
{
    /// <summary>
    /// Primary key of the role.
    /// </summary>
    public int Id { get; protected set; }

    /// <summary>
    /// Unique name of the role (e.g., Admin, Manager, User).
    /// </summary>
    public string Name { get; protected set; } = string.Empty;

    /// <summary>
    /// Users associated with this role.
    /// </summary>
    public ICollection<UserRole> UserRoles { get; protected set; } = new List<UserRole>();

    // EF Core constructor
    protected Role() { }

    public Role(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
