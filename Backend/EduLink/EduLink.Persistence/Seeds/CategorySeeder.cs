using EduLink.Domain.Learning.Aggregates;
using EduLink.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Seeds;

internal static class CategorySeeder
{
    private static readonly (string Name, string Description)[] DefaultCategories =
    [
        ("Web Development", "HTML, CSS, JavaScript, frontend and backend web frameworks"),
        ("Mobile Development", "iOS, Android, React Native, and Flutter app development"),
        ("Data Science", "Data analysis, machine learning, statistics, and artificial intelligence"),
        ("Programming", "Core programming languages, algorithms, and software engineering"),
        ("Cloud & DevOps", "Cloud platforms, containers, CI/CD, and infrastructure"),
        ("Design", "UI/UX design, graphic design, and prototyping"),
        ("Business", "Management, entrepreneurship, finance, and marketing"),
        ("Mathematics", "Algebra, calculus, discrete math, and linear algebra"),
        ("Science", "Physics, chemistry, biology, and general sciences"),
        ("Languages", "Foreign languages, communication, and writing skills")
    ];

    public static async Task SeedAsync(ApplicationDbContext dbContext)
    {
        var existingNames = await dbContext.Categories
            .Select(c => c.Name)
            .ToListAsync();

        var existingSet = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);

        var categoriesToAdd = DefaultCategories
            .Where(c => !existingSet.Contains(c.Name))
            .Select(c => new Category(c.Name, c.Description))
            .ToList();

        if (categoriesToAdd.Count == 0)
            return;

        await dbContext.Categories.AddRangeAsync(categoriesToAdd);
        await dbContext.SaveChangesAsync();
    }
}
