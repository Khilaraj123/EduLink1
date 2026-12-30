using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduLink.Application.DTOs.Auth;
using EduLink.Application.DTOs.Course;
using EduLink.IntegrationTest.Infrastructure;

namespace EduLink.IntegrationTest.Categories;

public class CategoriesControllerIntegrationTests : IntegrationTestBase
{
    public CategoriesControllerIntegrationTests(EduLinkWebApplicationFactory factory)
        : base(factory)
    {
    }

    private async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = Factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@edulink.com",
            Password = "Admin@12345!"
        });
        response.EnsureSuccessStatusCode();

        var auth = await ReadAsAsync<AuthResponseDto>(response);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        return client;
    }

    [Fact]
    public async Task GetAll_ReturnsSeededBasicCategories()
    {
        // Act
        var response = await Client.GetAsync("/api/categories");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var categories = await ReadAsAsync<List<CategoryDto>>(response);
        Assert.NotNull(categories);
        Assert.Contains(categories, c => c.Name == "Web Development" && c.CreatedBy == null);
        Assert.Contains(categories, c => c.Name == "Data Science" && c.CreatedBy == null);
        Assert.Contains(categories, c => c.Name == "Programming" && c.CreatedBy == null);
    }

    [Fact]
    public async Task Instructor_CanCreateAndEditOwnCategory()
    {
        // Arrange
        var instructorClient = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateCategoryDto(
            $"Robotics {Guid.NewGuid():N}",
            "Hands-on robotics fundamentals");

        // Act - Create
        var createResponse = await instructorClient.PostAsJsonAsync("/api/categories", createDto);
        var createBody = await createResponse.Content.ReadAsStringAsync();

        // Assert - Create
        Assert.True(createResponse.StatusCode == HttpStatusCode.OK,
            $"Expected OK but got {createResponse.StatusCode}. Body: {createBody}");

        var created = await ReadAsAsync<CategoryDto>(createResponse);
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(createDto.Name, created.Name);
        Assert.Equal(createDto.Description, created.Description);
        Assert.NotNull(created.CreatedBy);

        // Act - Edit own category
        var updateDto = new UpdateCategoryDto(
            $"Applied Robotics {Guid.NewGuid():N}",
            "Updated robotics curriculum");
        var updateResponse = await instructorClient.PutAsJsonAsync(
            $"/api/categories/update/{created.Id}",
            updateDto);
        var updateBody = await updateResponse.Content.ReadAsStringAsync();

        // Assert - Edit
        Assert.True(updateResponse.StatusCode == HttpStatusCode.OK,
            $"Expected OK but got {updateResponse.StatusCode}. Body: {updateBody}");

        var updated = await ReadAsAsync<CategoryDto>(updateResponse);
        Assert.NotNull(updated);
        Assert.Equal(updateDto.Name, updated.Name);
        Assert.Equal(updateDto.Description, updated.Description);
        Assert.Equal(created.CreatedBy, updated.CreatedBy);
    }

    [Fact]
    public async Task Instructor_CannotEditAnotherInstructorsCategory()
    {
        // Arrange
        var ownerClient = await CreateAuthenticatedClientAsync("Instructor");
        var otherInstructorClient = await CreateAuthenticatedClientAsync("Instructor");

        var createResponse = await ownerClient.PostAsJsonAsync("/api/categories",
            new CreateCategoryDto($"Astronomy {Guid.NewGuid():N}", "Stars and galaxies"));
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
        var created = await ReadAsAsync<CategoryDto>(createResponse);

        // Act
        var updateResponse = await otherInstructorClient.PutAsJsonAsync(
            $"/api/categories/update/{created!.Id}",
            new UpdateCategoryDto($"Hijacked {Guid.NewGuid():N}", "Unauthorized edit"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);
    }

    [Fact]
    public async Task Instructor_CannotEditSeededCategory()
    {
        // Arrange
        var instructorClient = await CreateAuthenticatedClientAsync("Instructor");
        var listResponse = await Client.GetAsync("/api/categories");
        var categories = await ReadAsAsync<List<CategoryDto>>(listResponse);
        var seeded = categories!.First(c => c.CreatedBy == null);

        // Act
        var updateResponse = await instructorClient.PutAsJsonAsync(
            $"/api/categories/update/{seeded.Id}",
            new UpdateCategoryDto($"Modified {seeded.Name}", "Should fail"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);
    }

    [Fact]
    public async Task Admin_CanEditInstructorCategory()
    {
        // Arrange
        var instructorClient = await CreateAuthenticatedClientAsync("Instructor");
        var adminClient = await CreateAdminClientAsync();

        var createResponse = await instructorClient.PostAsJsonAsync("/api/categories",
            new CreateCategoryDto($"Cybersecurity {Guid.NewGuid():N}", "Initial description"));
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
        var created = await ReadAsAsync<CategoryDto>(createResponse);

        var updateDto = new UpdateCategoryDto(
            $"Cybersecurity Pro {Guid.NewGuid():N}",
            "Updated by admin");

        // Act
        var updateResponse = await adminClient.PutAsJsonAsync(
            $"/api/categories/update/{created!.Id}",
            updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await ReadAsAsync<CategoryDto>(updateResponse);
        Assert.Equal(updateDto.Name, updated!.Name);
        Assert.Equal(updateDto.Description, updated.Description);
    }

    [Fact]
    public async Task Student_CannotCreateCategory()
    {
        // Arrange
        var studentClient = await CreateAuthenticatedClientAsync("Student");

        // Act
        var response = await studentClient.PostAsJsonAsync("/api/categories",
            new CreateCategoryDto($"Student Cat {Guid.NewGuid():N}", "Should be forbidden"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
