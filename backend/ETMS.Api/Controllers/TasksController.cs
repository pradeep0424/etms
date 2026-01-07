using ETMS.Application.Common.Pagination;
using ETMS.Application.Dtos;
using ETMS.Application.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ETMS.Api.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
[EnableRateLimiting("default")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Creates a new task.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var id = await _taskService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            null);
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTaskRequest request)
    {
        await _taskService.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>
    /// Updates the status of a task.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin,Manager,User")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateTaskStatus(
        Guid id,
        [FromBody] UpdateTaskStatusDto dto)
    {
        await _taskService.UpdateTaskStatusAsync(id, dto.StatusId);
        return NoContent();
    }

    /// <summary>
    /// Deletes a task.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _taskService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Retrieves a task by identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetById(Guid id)
    {
        var task = await _taskService.GetByIdAsync(id);
        return Ok(task);
    }

    /// <summary>
    /// Retrieves paginated tasks with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<TaskResponse>>> Get(
        [FromQuery] int? statusId,
        [FromQuery] int? priorityId,
        [FromQuery] string sortBy = "duedate",
        [FromQuery] bool sortDesc = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _taskService.GetAsync(
            statusId,
            priorityId,
            sortBy,
            sortDesc,
            new PagedRequest(pageNumber, pageSize));

        return Ok(result);
    }
}
