using ETMS.Domain.Common;
using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TaskStatus = ETMS.Domain.Entities.TaskStatus;

namespace ETMS.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for ETMS.
/// </summary>
public sealed class EtmsDbContext : DbContext
{
    public EtmsDbContext(DbContextOptions<EtmsDbContext> options)
        : base(options)
    {
    }

    // ---------------- DbSets ----------------

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskStatus> TaskStatuses => Set<TaskStatus>();
    public DbSet<TaskPriority> TaskPriorities => Set<TaskPriority>();
    public DbSet<TaskAuditLog> TaskAuditLogs => Set<TaskAuditLog>();

    // ---------------- Model Configuration ----------------

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Automatically apply all IEntityTypeConfiguration<T>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EtmsDbContext).Assembly);
    }

    // ---------------- SaveChanges Overrides ----------------

    public override int SaveChanges()
    {
        ApplyAuditInfo();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    // ---------------- Audit Handling ----------------

    private void ApplyAuditInfo()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.MarkCreated(utcNow);
                    break;

                case EntityState.Modified:
                    entry.Entity.MarkUpdated(utcNow);
                    break;
            }
        }
    }
}
