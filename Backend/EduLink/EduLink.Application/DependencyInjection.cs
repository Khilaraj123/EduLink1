using EduLink.Application.Mappings;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EduLink.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<UserMappingProfile>();
            cfg.AddProfile<CourseMappingProfile>();
            cfg.AddProfile<AssignmentMappingProfile>();
            cfg.AddProfile<CommunityMappingProfile>();
            cfg.AddProfile<ClassroomMappingProfile>();
            cfg.AddProfile<CertificateMappingProfile>();
        });

        return services;
    }
}