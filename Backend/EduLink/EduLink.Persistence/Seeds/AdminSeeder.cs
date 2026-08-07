using EduLink.Domain.Identity.Aggregates;
using Microsoft.AspNetCore.Identity;

namespace EduLink.Persistence.Seeds;

internal static class AdminSeeder
{
    public static async Task SeedAsync(UserManager<User> userManager)
    {
        const string adminEmail = "admin@edulink.com";
        const string adminPassword = "Admin@12345!";

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

        if (existingAdmin is not null)
            return; // Admin already exists

        var adminUser = new User("Admin User", adminEmail)
        {
            UserName = adminEmail,
            EmailConfirmed = true
        };

        adminUser.Verify(); // Mark as verified

        var result = await userManager.CreateAsync(adminUser, adminPassword);

        if (!result.Succeeded)
            throw new Exception($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        // Assign Admin role
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}