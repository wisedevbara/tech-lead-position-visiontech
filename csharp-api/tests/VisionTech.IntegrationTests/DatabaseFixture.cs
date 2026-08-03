namespace VisionTech.IntegrationTests;

using Microsoft.Extensions.Configuration;
using Testcontainers;
using Testcontainers.Containers.Builders;
using Testcontainers.Containers.Modules;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

/// <summary>
/// Fixture for database-backed integration tests
/// </summary>
public class DatabaseFixture : IAsyncLifetime
{
    public PostgreSqlContainer Database { get; private set; } = null!;
    public RedisContainer Redis { get; private set; } = null!;
    public string ConnectionString { get; private set; } = null!;
    public string RedisConnectionString { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Database = new PostgreSqlBuilder()
            .WithDatabase("visiontech_test")
            .WithUsername("testuser")
            .WithPassword("TestPass123!")
            .WithPortBinding(5433, 5432)
            .Build();

        Redis = new RedisBuilder()
            .WithPortBinding(6380, 6379)
            .Build();

        await Database.StartAsync();
        await Redis.StartAsync();

        ConnectionString = Database.GetConnectionString();
        RedisConnectionString = Redis.GetConnectionString();
    }

    public async Task DisposeAsync()
    {
        await Database.DisposeAsync();
        await Redis.DisposeAsync();
    }

    public IConfiguration Configuration => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            {"ConnectionStrings:DefaultConnection", ConnectionString},
            {"ConnectionStrings:Redis", RedisConnectionString}
        })
        .Build();
}
