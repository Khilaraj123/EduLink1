using Asp.Versioning;
using EduLink.Application;
using EduLink.Infrastructure;
using EduLink.Persistence;
using EduLink.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace EduLink.API.Extensions;

public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add Persistence Layer
        services.AddPersistence(configuration);

        // Add Infrastructure Layer
        services.AddInfrastructure(configuration);

        // Add Application Layer
        services.AddApplication();

        // Add Authentication & Authorization
        services.AddAuthenticationConfiguration(configuration);

        // Add API Versioning
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // Add Health Checks
        services.AddHealthChecks();

        return services;
    }

    /// <summary>
    /// Configure JWT authentication
    /// </summary>
    private static IServiceCollection AddAuthenticationConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["Secret"];
        var issuer = jwtSettings["Issuer"] ?? "EduLink";
        var audience = jwtSettings["Audience"] ?? "EduLink-Users";

        if (string.IsNullOrWhiteSpace(secretKey))
            throw new InvalidOperationException("JWT Secret key is not configured in appsettings.json");

        var key = Encoding.ASCII.GetBytes(secretKey);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        return context.Response.WriteAsJsonAsync(new
                        {
                            message = "Unauthorized: Invalid or missing token"
                        });
                    },
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";

                        return context.Response.WriteAsJsonAsync(new
                        {
                            message = "Forbidden: You do not have permission to access this resource"
                        });
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }

  
}