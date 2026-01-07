namespace ETMS.Domain.Entities;

/// <summary>
/// Represents a task status (e.g., Open, In Progress, Completed).
/// </summary>
public class TaskStatus
{
    /// <summary>
    /// Primary key of the status.
    /// </summary>
    public int Id { get; protected set; }

    /// <summary>
    /// Unique name of the status.
    /// </summary>
    public string Name { get; protected set; } = string.Empty;

    // EF Core constructor
    protected TaskStatus() { }

    public TaskStatus(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
