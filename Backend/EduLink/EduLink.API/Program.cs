using EduLink.API.Extensions;
using EduLink.API.Middleware;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Infrastructure.Realtime.Hubs;
using EduLink.Persistence.Context;
using EduLink.Persistence.Seeds;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Serilog;
using Hangfire;
using Hangfire.PostgreSql;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("Starting EduLink API");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, loggerConfig) =>
    {
        var logFilePath = context.Configuration["Logging:FilePath"]
            ?? Path.Combine(context.HostingEnvironment.ContentRootPath, "Logs", "edulink-.log");

        var logDirectory = Path.GetDirectoryName(logFilePath);
        if (!string.IsNullOrEmpty(logDirectory))
            Directory.CreateDirectory(logDirectory);

        loggerConfig
            .ReadFrom.Configuration(context.Configuration)
            .WriteTo.Console()
            .WriteTo.File(
                path: logFilePath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true)
            .Enrich.FromLogContext();
    });

    QuestPDF.Settings.License = LicenseType.Community;

    // Add ASP.NET Core Identity (must be BEFORE JWT config to avoid overriding it)
    builder.Services
        .AddIdentity<User, IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

    // Add services to the container.
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddApplicationServices(builder.Configuration);
    builder.Services.AddCorsConfiguration(builder.Configuration);
    builder.Services.AddSwaggerConfiguration();

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<EduLink.API.Filters.ValidationFilter>();
        options.SuppressAsyncSuffixInActionNames = false;
    });

    builder.Services.AddSignalR();

    // Configure Hangfire
    builder.Services.AddHangfire(config => config
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UsePostgreSqlStorage(configOptions => configOptions.UseNpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"))));
        
    builder.Services.AddHangfireServer();

    var app = builder.Build();

    // Custom Middlewares
    app.UseSecurityHeadersMiddleware();
    app.UseExceptionMiddleware();
    app.UseRequestLoggingMiddleware();
    app.UsePerformanceMonitoringMiddleware();



    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwaggerConfiguration();
    }
    else
    {
        app.UseHsts();
    }

    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }
    app.UseCorsConfiguration();
    app.UseRateLimitingMiddleware();

    var webRoot = app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot");
    Directory.CreateDirectory(Path.Combine(webRoot, "uploads", "videos"));
    Directory.CreateDirectory(Path.Combine(webRoot, "uploads", "images"));
    app.UseStaticFiles();

    app.UseAuthentication();
    app.UseAuthorization();

    // Health check endpoint
    app.MapHealthChecks("/health");
    app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = healthCheck => healthCheck.Tags.Contains("ready")
    });

    app.MapControllers();

    // Map SignalR hubs
    app.MapHub<NotificationHub>("/hubs/notifications");
    app.MapHub<ChatHub>("/hubs/chat");
    app.MapHub<ClassroomHub>("/hubs/classroom");
    app.MapHub<LiveSessionHub>("/hubs/live-session");
    app.MapHub<PresenceHub>("/hubs/presence");

    // Configure Hangfire Dashboard
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new Hangfire.Dashboard.LocalRequestsOnlyAuthorizationFilter() }
    });

    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Apply migrations
        dbContext.Database.Migrate();

        // Seed data
        await DataSeeder.SeedAsync(app.Services);
    }

    app.Run();

    return;
}
catch (Exception ex)
{
    Log.Fatal(ex, "EduLink API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
