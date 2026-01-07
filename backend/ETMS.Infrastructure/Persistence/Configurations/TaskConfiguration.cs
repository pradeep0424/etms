using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ETMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for <see cref="TaskItem"/>.
/// </summary>
public sealed class TaskConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");

        // ---------------- Keys ----------------
        builder.HasKey(t => t.Id);

        // ---------------- Properties ----------------
        builder.Property(t => t.Title)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(t => t.Description)
               .HasMaxLength(2000);

        builder.Property(t => t.DueDate)
               .IsRequired();

        // ---------------- Audit / Soft Delete ----------------
        builder.HasQueryFilter(t => !t.IsDeleted);

        // ---------------- Relationships ----------------

        builder.HasOne(t => t.Status)
               .WithMany()
               .HasForeignKey(t => t.StatusId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Priority)
               .WithMany()
               .HasForeignKey(t => t.PriorityId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.AssignedUser)
               .WithMany()
               .HasForeignKey(t => t.AssignedUserId)
               .OnDelete(DeleteBehavior.Restrict);

        // ---------------- Indexes ----------------
        builder.HasIndex(t => t.DueDate);
        builder.HasIndex(t => t.StatusId);
        builder.HasIndex(t => t.PriorityId);
        builder.HasIndex(t => t.AssignedUserId);
    }
}
