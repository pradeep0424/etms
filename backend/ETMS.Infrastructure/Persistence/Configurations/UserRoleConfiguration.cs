using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ETMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for <see cref="UserRole"/> join entity.
/// </summary>
public sealed class UserRoleConfiguration
    : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");

        // ---------------- Composite Key ----------------
        builder.HasKey(ur => new { ur.UserId, ur.RoleId });

        // ---------------- Relationships ----------------
        builder.HasOne(ur => ur.User)
               .WithMany(u => u.UserRoles)
               .HasForeignKey(ur => ur.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ur => ur.Role)
               .WithMany(r => r.UserRoles)
               .HasForeignKey(ur => ur.RoleId)
               .OnDelete(DeleteBehavior.Cascade);

        // ---------------- Indexes ----------------
        builder.HasIndex(ur => ur.RoleId);
    }
}
