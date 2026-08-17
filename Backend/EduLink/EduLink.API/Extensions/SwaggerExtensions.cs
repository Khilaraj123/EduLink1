using Microsoft.OpenApi;
using System.Reflection;
using Swashbuckle.AspNetCore;

namespace EduLink.API.Extensions;

public static class SwaggerExtensions
{
    /// <summary>
    /// Add Swagger/OpenAPI configuration to the service collection
    /// </summary>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            // API Info
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "EduLink API",
                Version = "v1.0",
                Description = "University Learning Management System API",
                TermsOfService = new Uri("https://example.com/terms"),
                Contact = new OpenApiContact
                {
                    Name = "EduLink Support",
                    Email = "support@edulink.com",
                    Url = new Uri("https://example.com/contact")
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // JWT Authentication in Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer' followed by a space and your JWT token.",
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });

            // XML comments for documentation
            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);

            // Include application layer XML comments
            var applicationXmlPath = Path.Combine(
                AppContext.BaseDirectory,
                "EduLink.Application.xml");
            if (File.Exists(applicationXmlPath))
                options.IncludeXmlComments(applicationXmlPath);

            // Schema customization
            options.CustomSchemaIds(type => type.FullName);

            // Use enums as strings
            options.UseInlineDefinitionsForEnums();

            // Order endpoints by path, then by method
            options.OrderActionsBy(description =>
                $"{description.ActionDescriptor.RouteValues["controller"]}_{description.HttpMethod}");

            // Add operation filter for default responses
            options.OperationFilter<SwaggerDefaultResponsesFilter>();
        });

        return services;
    }

    /// <summary>
    /// Use Swagger and Swagger UI in the pipeline
    /// </summary>
    public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "EduLink API v1.0");
            options.RoutePrefix = "swagger";

            // UI Customization
            options.DefaultModelsExpandDepth(2);
            options.DefaultModelExpandDepth(2);
            options.DisplayOperationId();
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
            options.InjectStylesheet("/swagger-custom.css");

            // Inject custom JavaScript
            options.InjectJavascript("/swagger-custom.js");
        });

        return app;
    }
}

/// <summary>
/// Filter to add default responses to all operations
/// </summary>
public class SwaggerDefaultResponsesFilter : Swashbuckle.AspNetCore.SwaggerGen.IOperationFilter
{
    public void Apply(OpenApiOperation operation, Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    {
        if (operation == null) return;
        operation.Responses ??= new();

        // Add 401 response for authenticated endpoints
        if (context.MethodInfo
            .GetCustomAttributes()
            .OfType<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()
            .Any())
        {
            operation.Responses.TryAdd("401", new OpenApiResponse
            {
                Description = "Unauthorized - Authentication required",
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    {
                        "application/json",
                        new OpenApiMediaType
                        {
                            Schema = new OpenApiSchema
                            {
                                Type = JsonSchemaType.Object,
                                Properties = new Dictionary<string, IOpenApiSchema>
                                {
                                    {
                                        "message",
                                        new OpenApiSchema { Type = JsonSchemaType.String }
                                    }
                                }
                            }
                        }
                    }
                }
            });
        }

        // Add 500 response for all operations
        operation.Responses.TryAdd("500", new OpenApiResponse
        {
            Description = "Internal Server Error"
        });
    }
}