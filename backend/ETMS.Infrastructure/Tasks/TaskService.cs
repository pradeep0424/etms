using ETMS.Application.Common.Interfaces;
using ETMS.Application.Common.Pagination;
using ETMS.Application.Tasks;
using ETMS.Domain.Entities;
using ETMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ETMS.Infrastructure.Tasks;

public sealed class TaskService : ITaskService
{
    private readonly EtmsDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IMemoryCache _cache;

    private const string TaskCacheVersionKey = "tasks:version";

    public TaskService(
        EtmsDbContext context,
        ICurrentUserService currentUser,
        IMemoryCache cache)
    {
        _context = context;
        _currentUser = currentUser;
        _cache = cache;
    }

    // ---------------- Create ----------------

    public async Task<Guid> CreateAsync(CreateTaskRequest request)
    {
        var task = new TaskItem(
            id: Guid.NewGuid(),
            title: request.Title,
            dueDate: request.DueDate,
            statusId: request.StatusId,
            priorityId: request.PriorityId,
            assignedUserId: request.AssignedUserId,
            description: request.Description
        );

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        InvalidateTaskCache();

        return task.Id;
    }

    // ---------------- Update ----------------

    public async Task UpdateAsync(Guid taskId, UpdateTaskRequest request)
    {
        var task = await GetTaskOrThrow(taskId);

        task.UpdateDetails(
            title: request.Title,
            description: request.Description,
            dueDate: request.DueDate,
            priorityId: request.PriorityId,
            statusId: request.StatusId,
            assignedUserId: request.AssignedUserId,
            updatedBy: _currentUser.UserId
        );

        await _context.SaveChangesAsync();
        InvalidateTaskCache();
    }

    // ---------------- Delete (Soft) ----------------

    public async Task DeleteAsync(Guid taskId)
    {
        var task = await GetTaskOrThrow(taskId);

        task.MarkDeleted(_currentUser.UserId);

        await _context.SaveChangesAsync();
        InvalidateTaskCache();
    }

    // ---------------- Read ----------------

    public async Task<TaskResponse> GetByIdAsync(Guid taskId)
    {
        var task = await _context.Tasks
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task is null)
            throw new InvalidOperationException("Task not found");

        return Map(task);
    }

    public async Task<PagedResponse<TaskResponse>> GetAsync(
        int? statusId,
        int? priorityId,
        string? sortBy,
        bool sortDesc,
        PagedRequest page)
    {
        var version = GetTaskCacheVersion();

        var cacheKey =
            $"tasks:v{version}:{statusId}:{priorityId}:{sortBy}:{sortDesc}:{page.PageNumber}:{page.PageSize}:{_currentUser.UserId}";

        if (_cache.TryGetValue(cacheKey, out PagedResponse<TaskResponse>? cached))
            return cached!;

        var query = _context.Tasks
            .AsNoTracking()
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.AssignedUser)
            .AsQueryable();

        if (_currentUser.IsNormalUser)
            query = query.Where(t => t.AssignedUserId == _currentUser.UserId);

        if (statusId.HasValue)
            query = query.Where(t => t.StatusId == statusId);

        if (priorityId.HasValue)
            query = query.Where(t => t.PriorityId == priorityId);

        query = sortBy switch
        {
            "duedate" => sortDesc
                ? query.OrderByDescending(t => t.DueDate)
                : query.OrderBy(t => t.DueDate),

            "priority" => sortDesc
                ? query.OrderByDescending(t => t.PriorityId)
                : query.OrderBy(t => t.PriorityId),

            _ => query.OrderBy(t => t.DueDate)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page.PageNumber - 1) * page.PageSize)
            .Take(page.PageSize)
            .Select(t => Map(t))
            .ToListAsync();

        var result = new PagedResponse<TaskResponse>(
            items,
            totalCount,
            page.PageNumber,
            page.PageSize);

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));

        return result;
    }

    // ---------------- Status Update ----------------

    public async Task UpdateTaskStatusAsync(Guid taskId, int statusId)
    {
        var task = await GetTaskOrThrow(taskId);
        var oldStatusId = task.StatusId;

        task.UpdateStatus(statusId, _currentUser.UserId);

        await _context.SaveChangesAsync();

        _context.TaskAuditLogs.Add(
            TaskAuditLog.StatusChanged(
                taskId,
                oldStatusId,
                statusId,
                _currentUser.UserId));

        await _context.SaveChangesAsync();

        InvalidateTaskCache();
    }

    // ---------------- Helpers ----------------

    private async Task<TaskItem> GetTaskOrThrow(Guid taskId)
        => await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId)
           ?? throw new InvalidOperationException("Task not found");

    private static TaskResponse Map(TaskItem task)
        => new(
            task.Id,
            task.Title,
            task.Description,
            task.DueDate,
            task.Status.Name,
            task.Status.Id,
            task.Priority.Name,
            task.AssignedUser?.Email,
            task.AssignedUserId
        );

    private void InvalidateTaskCache()
        => _cache.Set(TaskCacheVersionKey, DateTime.UtcNow.Ticks);

    private long GetTaskCacheVersion()
        => _cache.TryGetValue(TaskCacheVersionKey, out long version)
            ? version
            : (_cache.Set(TaskCacheVersionKey, DateTime.UtcNow.Ticks),
               (long)_cache.Get(TaskCacheVersionKey)!) switch
            { var (_, v) => v };
}
