namespace ETMS.Application.Tasks;

/// <summary>
/// Represents a task returned to API consumers.
/// </summary>
/// <param name="Id">Unique identifier of the task.</param>
/// <param name="Title">Title of the task.</param>
/// <param name="Description">Optional task description.</param>
/// <param name="DueDate">Task due date (UTC).</param>
/// <param name="Status">Human-readable status name.</param>
/// <param name="StatusId">Status identifier.</param>
/// <param name="Priority">Human-readable priority name.</param>
/// <param name="AssignedUserEmail">Email of the assigned user, if any.</param>
/// <param name="AssignedUserId">Identifier of the assigned user, if any.</param>
public sealed record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    DateTime DueDate,
    string Status,
    int StatusId,
    string Priority,
    string? AssignedUserEmail,
    Guid? AssignedUserId
);
