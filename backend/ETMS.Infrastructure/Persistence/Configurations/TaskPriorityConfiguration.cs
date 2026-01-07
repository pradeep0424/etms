using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ETMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for <see cref="TaskPriority"/>.
/// </summary>
public sealed class TaskPriorityConfiguration
    : IEntityTypeConfiguration<TaskPriority>
{
    public void Configure(EntityTypeBuilder<TaskPriority> builder)
    {
        builder.ToTable("TaskPriorities");

        // ---------------- Keys ----------------
        builder.HasKey(p => p.Id);

        // ---------------- Properties ----------------
        builder.Property(p => p.Name)
               .HasMaxLength(50)
               .IsRequired();

        // ---------------- Indexes ----------------
        builder.HasIndex(p => p.Name)
               .IsUnique();

        // ---------------- Seed Data ----------------
        builder.HasData(
            new { Id = 1, Name = "Low" },
            new { Id = 2, Name = "Medium" },
            new { Id = 3, Name = "High" }
        );
    }
}
