namespace ETMS.Domain.Common;

/// <summary>
/// Base class for entities that require audit tracking and soft deletion.
/// </summary>
public abstract class AuditableEntity
{
    /// <summary>
    /// Date and time when the entity was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Identifier of the user who created the entity.
    /// </summary>
    public Guid CreatedBy { get; protected set; }

    /// <summary>
    /// Date and time when the entity was last updated (UTC).
    /// </summary>
    public DateTime? UpdatedAt { get; protected set; }

    /// <summary>
    /// Identifier of the user who last updated the entity.
    /// </summary>
    public Guid? UpdatedBy { get; protected set; }

    /// <summary>
    /// Indicates whether the entity has been soft-deleted.
    /// </summary>
    public bool IsDeleted { get; protected set; }


    // ---------------- Domain-controlled hooks ----------------

    public void MarkCreated(DateTime utcNow)
    {
        CreatedAt = utcNow;
        IsDeleted = false;
    }

    public void MarkUpdated(DateTime utcNow)
    {
        UpdatedAt = utcNow;
    }
}
