using Microsoft.EntityFrameworkCore;
using VisionTech.Domain.Entities;

namespace VisionTech.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext for VisionTech
/// Configured for PostgreSQL
/// Timestamps are managed by the domain entities (Create/Update methods),
/// so this context does not override SaveChanges for timestamp handling.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<User> Users => Set<User>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<WebSocketConnection> WebSocketConnections => Set<WebSocketConnection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
