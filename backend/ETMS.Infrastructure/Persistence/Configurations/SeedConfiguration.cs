using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskStatus = ETMS.Domain.Entities.TaskStatus;

namespace ETMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// Seeds static lookup data required by the application.
/// </summary>
public sealed class SeedConfiguration :
    IEntityTypeConfiguration<TaskStatus>,
    IEntityTypeConfiguration<TaskPriority>,
    IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<TaskStatus> builder)
        => builder.HasData(TaskStatuses);

    public void Configure(EntityTypeBuilder<TaskPriority> builder)
        => builder.HasData(TaskPriorities);

    public void Configure(EntityTypeBuilder<Role> builder)
        => builder.HasData(Roles);

    // ---------------- Seed Data ----------------

    private static readonly object[] TaskStatuses =
    {
        new { Id = 1, Name = "Pending" },
        new { Id = 2, Name = "InProgress" },
        new { Id = 3, Name = "Completed" },
        new { Id = 4, Name = "Archived" }
    };

    private static readonly object[] TaskPriorities =
    {
        new { Id = 1, Name = "Low" },
        new { Id = 2, Name = "Medium" },
        new { Id = 3, Name = "High" }
    };

    private static readonly object[] Roles =
    {
        new { Id = 1, Name = "Admin" },
        new { Id = 2, Name = "Manager" },
        new { Id = 3, Name = "User" }
    };
}
