using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using VisionTech.Api.Filters;
using VisionTech.Api.Middleware;
using VisionTech.Application.Services;
using VisionTech.Application.Validators;
using VisionTech.Infrastructure.Data;
using VisionTech.Infrastructure.Extensions;
using VisionTech.Infrastructure.WebSocket;
using FluentValidation;
using FluentValidation.AspNetCore;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// ─── Configuration ──────────────────────────────────────────────────────────
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration));

// ─── Services ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ─── Swagger/OpenAPI ────────────────────────────────────────────────────────
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "VisionTech API",
        Version = "v1",
        Description = "REST API for VisionTech - Tech Lead Assignment",
        Contact = new OpenApiContact
        {
            Name = "Hermes Fullstack Developer",
            Email = "dev@visiontech.local"
        }
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ─── Infrastructure Layer ───────────────────────────────────────────────────
builder.Services.AddInfrastructure(builder.Configuration);

// ─── Application Layer ───────────────────────────────────────────────────────
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMessageService, MessageService>();

// WebSocket service holds connection state across requests -> must be Singleton
builder.Services.AddSingleton<IWebSocketService, WebSocketService>();

// ─── Validation ─────────────────────────────────────────────────────────────
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateMessageValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<WebSocketMessageValidator>();
builder.Services.AddFluentValidationAutoValidation();

// ─── Authentication (JWT Bearer) ───────────────────────────────────────────
var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
    ?? builder.Configuration["JWT:SecretKey"]
    ?? "visiontech-super-secret-key-change-in-production-min-64-char-length";

var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
    ?? builder.Configuration["JWT:Issuer"]
    ?? "https://api.visiontech.local";

var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
    ?? builder.Configuration["JWT:Audience"]
    ?? "https://visiontech.local";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// ─── Authorization ────────────────────────────────────────────────────────
builder.Services.AddAuthorization();

// ─── CORS ───────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("VisionTechPolicy", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ─── Health Checks ──────────────────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database", tags: new[] { "db" });

// ─── JSON Options ───────────────────────────────────────────────────────────
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.WriteIndented = builder.Environment.IsDevelopment();
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

// ─── Middleware Pipeline ───────────────────────────────────────────────────

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "VisionTech API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseSerilogRequestLogging();

// Security Headers
app.Use(async (context, next) =>
{
    context.Response.AddSecurityHeaders();
    await next();
});

// CORRELATION ID MIDDLEWARE
app.UseMiddleware<CorrelationIdMiddleware>();

// EXCEPTION HANDLER MIDDLEWARE
app.UseMiddleware<ExceptionHandlerMiddleware>();

// CORS
app.UseCors("VisionTechPolicy");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// WEBSOCKET MIDDLEWARE
app.UseWebSocketMiddleware();

// Health Check Endpoints
app.MapHealthChecks("/api/healthz", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => true,
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var checkResponse = new HealthCheckResponseDto
        {
            Status = report.Status.ToString(),
            Checks = report.Entries.Select(entry => new HealthCheckEntryDto
            {
                Name = entry.Key,
                Status = entry.Value.Status.ToString(),
                Description = entry.Value.Description,
                Duration = entry.Value.Duration
            }).ToList(),
            TotalDuration = report.TotalDuration
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(checkResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
});

// API Controllers
app.MapControllers();

Log.Information("VisionTech API starting up...");

try
{
    // Ensure database is reachable and migrated
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "VisionTech API failed to start");
}
finally
{
    Log.CloseAndFlush();
}

// Health Check Response DTOs
public class HealthCheckResponseDto
{
    public string Status { get; set; } = null!;
    public List<HealthCheckEntryDto> Checks { get; set; } = new();
    public TimeSpan TotalDuration { get; set; }
}

public class HealthCheckEntryDto
{
    public string Name { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string? Description { get; set; }
    public TimeSpan Duration { get; set; }
}
