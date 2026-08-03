using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisionTech.Domain.Entities;

namespace VisionTech.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for User
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // NOTE: table renamed to `app_users` to avoid clashing with the
        // backend Express auth store which already owns the `users` table
        // (integer id + scrypt password hash). The C# API keeps its own
        // Guid-keyed user profile table in the same database.
        builder.ToTable("app_users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("username");

        builder.HasIndex(u => u.Username)
            .IsUnique()
            .IsUnique(); // Non-clustered unique index

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("email");

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.FirstName)
            .HasMaxLength(100)
            .HasColumnName("first_name");

        builder.Property(u => u.LastName)
            .HasMaxLength(100)
            .HasColumnName("last_name");

        builder.Property(u => u.AvatarUrl)
            .HasMaxLength(500)
            .HasColumnName("avatar_url");

        builder.Property(u => u.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasColumnName("status");

        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(u => u.DeletedAt)
            .HasColumnName("deleted_at");

        // Ignore deleted users in queries
        builder.HasQueryFilter(u => u.Status != UserStatus.Deleted);
    }
}
