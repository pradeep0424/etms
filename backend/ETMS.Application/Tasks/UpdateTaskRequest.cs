using System.ComponentModel.DataAnnotations;

namespace ETMS.Application.Tasks;

/// <summary>
/// Request payload for updating an existing task.
/// </summary>
/// <param name="Title">Updated title of the task.</param>
/// <param name="Description">Optional updated task description.</param>
/// <param name="DueDate">Updated due date of the task (UTC).</param>
/// <param name="PriorityId">Updated priority identifier.</param>
/// <param name="StatusId">Updated status identifier.</param>
/// <param name="AssignedUserId">Optional updated assigned user.</param>
public sealed record UpdateTaskRequest(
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
