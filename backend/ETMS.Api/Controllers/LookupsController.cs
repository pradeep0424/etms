using ETMS.Application.Dtos;
using ETMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ETMS.Api.Controllers;

[ApiController]
[Route("api/lookups")]
public sealed class LookupsController : ControllerBase
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);

    private readonly EtmsDbContext _dbContext;
    private readonly IMemoryCache _cache;

    public LookupsController(EtmsDbContext dbContext, IMemoryCache cache)
    {
        _dbContext = dbContext;
        _cache = cache;
    }

    /// <summary>
    /// Returns task statuses lookup.
    /// </summary>
    [HttpGet("statuses")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LookupDto>>> GetStatuses()
    {
        const string cacheKey = "lookups:statuses";

        var statuses = await _cache.GetOrCreateAsync(
            cacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;

                return await _dbContext.TaskStatuses
                    .AsNoTracking()
                    .OrderBy(s => s.Name)
                    .Select(s => new LookupDto(s.Id, s.Name))
                    .ToListAsync();
            });

        return Ok(statuses);
    }

    /// <summary>
    /// Returns task priorities lookup.
    /// </summary>
    [HttpGet("priorities")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LookupDto>>> GetPriorities()
    {
        const string cacheKey = "lookups:priorities";

        var priorities = await _cache.GetOrCreateAsync(
            cacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;

                return await _dbContext.TaskPriorities
                    .AsNoTracking()
                    .OrderBy(p => p.Name)
                    .Select(s => new LookupDto(s.Id, s.Name))
                    .ToListAsync();
            });

        return Ok(priorities);
    }
}
