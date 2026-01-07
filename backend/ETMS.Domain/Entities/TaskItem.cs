using ETMS.Domain.Common;

namespace ETMS.Domain.Entities;

/// <summary>
/// Represents a task aggregate root.
/// </summary>
public class TaskItem : AuditableEntity
{
    /// <summary>
    /// Primary key of the task.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Title of the task.
    /// </summary>
    public string Title { get; protected set; } = string.Empty;

    /// <summary>
    /// Optional description of the task.
    /// </summary>
    public string? Description { get; protected set; }

    /// <summary>
    /// Due date of the task (UTC).
    /// </summary>
    public DateTime DueDate { get; protected set; }

    /// <summary>
    /// Status identifier.
    /// </summary>
    public int StatusId { get; protected set; }

    /// <summary>
    /// Navigation property for status.
    /// </summary>
    public TaskStatus Status { get; protected set; } = null!;

    /// <summary>
    /// Priority identifier.
    /// </summary>
    public int PriorityId { get; protected set; }

    /// <summary>
    /// Navigation property for priority.
    /// </summary>
    public TaskPriority Priority { get; protected set; } = null!;

    /// <summary>
    /// Assigned user identifier (optional).
    /// </summary>
    public Guid? AssignedUserId { get; protected set; }

    /// <summary>
    /// Navigation property for assigned user.
    /// </summary>
    public User? AssignedUser { get; protected set; }

    // EF Core constructor
    protected TaskItem() { }

    public TaskItem(
        Guid id,
        string title,
        DateTime dueDate,
        int statusId,
        int priorityId,
        Guid? assignedUserId = null,
        string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        Id = id;
        Title = title;
        DueDate = dueDate;
        StatusId = statusId;
        PriorityId = priorityId;
        AssignedUserId = assignedUserId;
        Description = description;
    }

    public void MarkDeleted(Guid userId)
    {
        IsDeleted = true;
        UpdatedBy = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(int newStatusId, Guid updatedBy)
    {
        if (StatusId == newStatusId)
            return;

        StatusId = newStatusId;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
    string title,
    string? description,
    DateTime dueDate,
    int priorityId,
    int statusId,
    Guid? assignedUserId,
    Guid updatedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        Title = title;
        Description = description;
        DueDate = dueDate;
        PriorityId = priorityId;
        StatusId = statusId;
        AssignedUserId = assignedUserId;

        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

}
