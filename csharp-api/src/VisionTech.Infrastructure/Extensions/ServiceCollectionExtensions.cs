using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VisionTech.Domain.Interfaces;
using VisionTech.Infrastructure.Data;
using VisionTech.Infrastructure.Repositories;

namespace VisionTech.Infrastructure.Extensions;

/// <summary>
/// Extension methods for configuring infrastructure services
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? configuration["DB_CONNECTION_STRING"]
                ?? Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ??
                "Host=postgres;Port=5432;Database=visiontech_db;Username=visiontech;Password=visiontech123";

            options.UseNpgsql(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 10,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
            });
        });

        // Repositories
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IWebSocketRepository, WebSocketRepository>();

        return services;
    }

    public static async Task<IApplicationBuilder> UseInfrastructure(this IApplicationBuilder app)
    {
        // Ensure database is created and migrated
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        return app;
    }
}
