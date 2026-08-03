using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisionTech.Domain.Entities;

namespace VisionTech.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for WebSocketConnection
/// </summary>
public class WebSocketConnectionConfiguration : IEntityTypeConfiguration<WebSocketConnection>
{
    public void Configure(EntityTypeBuilder<WebSocketConnection> builder)
    {
        builder.ToTable("websocket_connections");

        builder.HasKey(w => w.ConnectionId);
        builder.Property(w => w.ConnectionId).HasColumnName("connection_id").ValueGeneratedNever();

        builder.Property(w => w.UserId)
            .IsRequired()
            .HasColumnName("user_id");

        builder.Property(w => w.ConnectedAt)
            .IsRequired()
            .HasColumnName("connected_at");

        builder.Property(w => w.LastActiveAt)
            .IsRequired()
            .HasColumnName("last_active_at");

        builder.Property(w => w.IsConnected)
            .IsRequired()
            .HasColumnName("is_connected");

        builder.HasIndex(w => w.UserId);
        builder.HasIndex(w => w.IsConnected);
    }
}
