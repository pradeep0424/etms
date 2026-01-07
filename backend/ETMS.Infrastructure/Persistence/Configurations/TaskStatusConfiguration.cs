using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskStatus = ETMS.Domain.Entities.TaskStatus;

namespace ETMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for <see cref="TaskStatus"/>.
/// </summary>
public sealed class TaskStatusConfiguration
    : IEntityTypeConfiguration<TaskStatus>
{
    public void Configure(EntityTypeBuilder<TaskStatus> builder)
    {
        builder.ToTable("TaskStatuses");

        // ---------------- Keys ----------------
        builder.HasKey(s => s.Id);

        // ---------------- Properties ----------------
        builder.Property(s => s.Name)
               .HasMaxLength(50)
               .IsRequired();

        // ---------------- Indexes ----------------
        builder.HasIndex(s => s.Name)
               .IsUnique();
    }
}
