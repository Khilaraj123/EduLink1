using Microsoft.AspNetCore.Identity;

namespace EduLink.Persistence.Seeds
{
    internal static class RoleSeeder
    {
        public static async Task SeedAsync(
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles =
            {
                "Admin",
                "Instructor",
                "Student",
                "Moderator",
                "InstitutionAdmin"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole<Guid>
                        {
                            Name = role
                        });
                }
            }
        }
    }
}