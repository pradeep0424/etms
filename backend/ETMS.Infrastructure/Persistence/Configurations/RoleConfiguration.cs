using ETMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ETMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for <see cref="Role"/> entity.
/// </summary>
public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        // Primary Key
        builder.HasKey(r => r.Id);

        // Properties
        builder.Property(r => r.Name)
               .HasMaxLength(50)
               .IsRequired();

        // Constraints
        builder.HasIndex(r => r.Name)
               .IsUnique();

        // Relationships
        builder.HasMany(r => r.UserRoles)
               .WithOne(ur => ur.Role)
               .HasForeignKey(ur => ur.RoleId);
    }
}
