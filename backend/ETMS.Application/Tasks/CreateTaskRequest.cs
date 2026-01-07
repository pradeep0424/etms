using System.ComponentModel.DataAnnotations;

namespace ETMS.Application.Tasks;

/// <summary>
/// Request payload for creating a new task.
/// </summary>
/// <param name="Title">Title of the task.</param>
/// <param name="Description">Optional task description.</param>
/// <param name="DueDate">Due date of the task (UTC).</param>
/// <param name="PriorityId">Priority identifier.</param>
/// <param name="StatusId">Status identifier.</param>
/// <param name="AssignedUserId">Optional user assigned to the task.</param>
public sealed record CreateTaskRequest(
    [Required, MaxLength(200)]
    string Title,

    string? Description,

    [Required]
    DateTime DueDate,

    [Range(1, 3)]
    int PriorityId,

    [Range(1, 4)]
    int StatusId,

    Guid? AssignedUserId
);
