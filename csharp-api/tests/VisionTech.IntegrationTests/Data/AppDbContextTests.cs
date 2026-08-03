using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using VisionTech.Domain.Entities;
using VisionTech.Infrastructure.Data;
using Xunit;

namespace VisionTech.IntegrationTests.Data;

public class AppDbContextTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public AppDbContextTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CanCreateDatabase()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        // Act
        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        
        // Assert
        var canConnect = await context.Database.CanConnectAsync();
        canConnect.Should().BeTrue();
    }

    [Fact]
    public async Task CanAddUser()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var user = User.Create("dbuser", "dbuser@example.com", "DB", "User");

        // Act
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        // Assert
        var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "dbuser");
        savedUser.Should().NotBeNull();
        savedUser!.Email.Should().Be("dbuser@example.com");
    }

    [Fact]
    public async Task CanAddMessage()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var user = User.Create("msguser", "msguser@example.com");
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        var message = Message.Create(user.Id, "Database test message");

        // Act
        await context.Messages.AddAsync(message);
        await context.SaveChangesAsync();

        // Assert
        var savedMessage = await context.Messages.FirstOrDefaultAsync(m => m.Id == message.Id);
        savedMessage.Should().NotBeNull();
        savedMessage!.Content.Should().Be("Database test message");
    }
}
