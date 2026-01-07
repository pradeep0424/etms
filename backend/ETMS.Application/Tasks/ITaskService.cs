using ETMS.Application.Common.Pagination;

namespace ETMS.Application.Tasks;

/// <summary>
/// Defines task-related application operations.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Creates a new task.
    /// </summary>
    /// <param name="request">Task creation payload.</param>
    /// <returns>Identifier of the newly created task.</returns>
    Task<Guid> CreateAsync(CreateTaskRequest request);

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    /// <param name="taskId">Identifier of the task to update.</param>
    /// <param name="request">Updated task data.</param>
    Task UpdateAsync(Guid taskId, UpdateTaskRequest request);

    /// <summary>
    /// Deletes a task.
    /// </summary>
    /// <param name="taskId">Identifier of the task to delete.</param>
    Task DeleteAsync(Guid taskId);

    /// <summary>
    /// Retrieves a task by identifier.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <returns>Task details.</returns>
    Task<TaskResponse> GetByIdAsync(Guid taskId);

    /// <summary>
    /// Retrieves paginated tasks with optional filtering and sorting.
    /// </summary>
    /// <param name="statusId">Optional status filter.</param>
    /// <param name="priorityId">Optional priority filter.</param>
    /// <param name="sortBy">Optional sort field.</param>
    /// <param name="sortDesc">Whether sorting is descending.</param>
    /// <param name="page">Paging parameters.</param>
    /// <returns>Paged task results.</returns>
    Task<PagedResponse<TaskResponse>> GetAsync(
        int? statusId,
        int? priorityId,
        string? sortBy,
        bool sortDesc,
        PagedRequest page);

    /// <summary>
    /// Updates only the status of a task.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="statusId">New status identifier.</param>
    Task UpdateTaskStatusAsync(Guid taskId, int statusId);
}
