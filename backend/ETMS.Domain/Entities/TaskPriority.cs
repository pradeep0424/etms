namespace ETMS.Domain.Entities;

/// <summary>
/// Represents a task priority (e.g., Low, Medium, High).
/// </summary>
public class TaskPriority
{
    /// <summary>
    /// Primary key of the priority.
    /// </summary>
    public int Id { get; protected set; }

    /// <summary>
    /// Unique name of the priority.
    /// </summary>
    public string Name { get; protected set; } = string.Empty;

    // EF Core constructor
    protected TaskPriority() { }

    public TaskPriority(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
