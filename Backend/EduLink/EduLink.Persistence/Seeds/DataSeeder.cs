using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Persistence.Seeds;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        // Seed roles first
        await RoleSeeder.SeedAsync(roleManager);

        // Then seed admin user
        await AdminSeeder.SeedAsync(userManager);
    }
}