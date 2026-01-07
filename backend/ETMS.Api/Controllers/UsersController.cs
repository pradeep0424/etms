using ETMS.Application.Users;
using ETMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ETMS.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin,Manager")]
public sealed class UsersController : ControllerBase
{
    private readonly EtmsDbContext _dbContext;

    public UsersController(EtmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Returns active users for task assignment.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserLookupResponse>>> GetUsers()
    {
        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .OrderBy(u => u.Email)
            .Select(u => new UserLookupResponse(
                u.Id,
                u.Email
            ))
            .ToListAsync();

        return Ok(users);
    }
}
