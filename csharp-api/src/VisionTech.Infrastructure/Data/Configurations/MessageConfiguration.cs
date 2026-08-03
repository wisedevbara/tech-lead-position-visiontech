using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisionTech.Domain.Entities;

namespace VisionTech.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for Message
/// </summary>
public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");

        builder.Property(m => m.UserId)
            .IsRequired()
            .HasColumnName("user_id");

        builder.HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(10000)
            .HasColumnName("content");

        builder.Property(m => m.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasColumnName("type");

        builder.Property(m => m.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(m => m.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(m => m.ReplyToId)
            .HasColumnName("reply_to_id");

        // Self-referencing relationship for replies
        builder.HasOne(m => m.ReplyTo)
            .WithMany()
            .HasForeignKey(m => m.ReplyToId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.CreatedAt);
        builder.HasIndex(m => m.UserId);
    }
}
