namespace ETMS.Domain.Entities;

/// <summary>
/// Represents an audit log entry for task-related changes.
/// </summary>
public class TaskAuditLog
{
    /// <summary>
    /// Primary key of the audit log entry.
    /// </summary>
    public long Id { get; protected set; }

    /// <summary>
    /// Identifier of the task associated with this audit entry.
    /// </summary>
    public Guid TaskId { get; protected set; }

    /// <summary>
    /// Navigation reference to the related task.
    /// </summary>
    public TaskItem Task { get; protected set; } = null!;

    /// <summary>
    /// Action performed (e.g., Created, Updated, StatusChanged).
    /// </summary>
    public string Action { get; protected set; } = string.Empty;

    /// <summary>
    /// Previous value before the change.
    /// </summary>
    public string? OldValue { get; protected set; }

    /// <summary>
    /// New value after the change.
    /// </summary>
    public string? NewValue { get; protected set; }

    /// <summary>
    /// Identifier of the user who performed the change.
    /// </summary>
    public Guid ChangedBy { get; protected set; }

    /// <summary>
    /// Date and time when the change occurred (UTC).
    /// </summary>
    public DateTime ChangedAt { get; protected set; }

    // EF Core constructor
    protected TaskAuditLog() { }

    public TaskAuditLog(
        Guid taskId,
        string action,
        Guid changedBy,
        string? oldValue = null,
        string? newValue = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);

        TaskId = taskId;
        Action = action;
        ChangedBy = changedBy;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedAt = DateTime.UtcNow;
    }

    public static TaskAuditLog StatusChanged(
    Guid taskId,
    int oldStatus,
    int newStatus,
    Guid userId)
    => new()
    {
        TaskId = taskId,
        Action = "StatusChanged",
        OldValue = oldStatus.ToString(),
        NewValue = newStatus.ToString(),
        ChangedBy = userId,
        ChangedAt = DateTime.UtcNow
    };

}
