namespace VisionTech.Api.IntegrationTests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

/// <summary>
/// Custom WebApplicationFactory for API integration tests
/// Uses Testcontainers for database isolation
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public PostgreSqlContainer Database { get; private set; } = null!;
    public RedisContainer Redis { get; private set; } = null!;

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var connectionString = Database.GetConnectionString();
        var redisConnectionString = Redis.GetConnectionString();

        builder.ConfigureAppConfiguration((context, config) =>
        {
            var testConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    {"ConnectionStrings:DefaultConnection", connectionString},
                    {"ConnectionStrings:Redis", redisConnectionString},
                    {"JWT:SecretKey", "test-secret-key-at-least-64-characters-long-1234567890"}
                })
                .Build();

            config.AddConfiguration(testConfig);
        });

        return base.CreateHost(builder);
    }

    public async Task InitializeAsync()
    {
        Database = new PostgreSqlBuilder()
            .WithDatabase("visiontech_api_test")
            .WithUsername("testuser")
            .WithPassword("TestPass123!")
            .WithPortBinding(5434, 5432)
            .Build();

        Redis = new RedisBuilder()
            .WithPortBinding(6381, 6379)
            .Build();

        await Database.StartAsync();
        await Redis.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await Database.DisposeAsync();
        await Redis.DisposeAsync();
    }
}
