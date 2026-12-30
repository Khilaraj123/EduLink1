using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Persistence.Context;

namespace EduLink.Persistence.Seeds;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Seed roles first
        await RoleSeeder.SeedAsync(roleManager);

        // Then seed admin user
        await AdminSeeder.SeedAsync(userManager);

        // Seed basic categories
        await CategorySeeder.SeedAsync(dbContext);
    }
}