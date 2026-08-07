using System.Net;
using System.Net.Http.Json;
using EduLink.Application.DTOs.Course;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.IntegrationTest.Infrastructure;

namespace EduLink.IntegrationTest.Courses;

public class CoursesControllerIntegrationTests : IntegrationTestBase
{
    public CoursesControllerIntegrationTests(EduLinkWebApplicationFactory factory) 
        : base(factory)
    {
    }

    [Fact]
    public async Task Create_WithValidDto_ReturnsCreated()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateCourseDto
        {
            InstructorId = Guid.NewGuid(),
            Title = $"Integration Test Course {Guid.NewGuid()}",
            Description = "A course for testing integration.",
            Price = 49.99m,
            Currency = "USD",
            Language = "en",
            Level = CourseLevel.Beginner,
            IsPublished = false
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/courses", createDto);
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.True(response.StatusCode == HttpStatusCode.Created, $"Expected Created but got {response.StatusCode}. Body: {body}");

        var createdCourse = await ReadAsAsync<CourseDto>(response);
        Assert.NotNull(createdCourse);
        Assert.NotEqual(Guid.Empty, createdCourse.Id);
        Assert.Equal(createDto.Title, createdCourse.Title);
        Assert.Equal(createDto.Description, createdCourse.Description);
        Assert.Equal(createDto.Price, createdCourse.Price);
        Assert.Equal(createDto.Level, createdCourse.Level);
    }

    [Fact]
    public async Task GetById_ForExistingCourse_ReturnsOk()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateCourseDto
        {
            InstructorId = Guid.NewGuid(),
            Title = $"Get By Id Test Course {Guid.NewGuid()}",
            Description = "Testing GetById endpoint correctly",
            Price = 19.99m,
            Currency = "USD",
            Language = "en",
            Level = CourseLevel.Beginner
        };
        var createResponse = await client.PostAsJsonAsync("/api/courses", createDto);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        Assert.True(createResponse.IsSuccessStatusCode, $"Failed to create course. Body: {createBody}");
        var createdCourse = await ReadAsAsync<CourseDto>(createResponse);

        // Act
        var getResponse = await client.GetAsync($"/api/courses/{createdCourse!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetchedCourse = await ReadAsAsync<CourseDto>(getResponse);
        Assert.NotNull(fetchedCourse);
        Assert.Equal(createdCourse.Id, fetchedCourse.Id);
        Assert.Equal(createDto.Title, fetchedCourse.Title);
    }

    [Fact]
    public async Task GetById_ForNonExistingCourse_ReturnsNotFound()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();

        // Act
        var response = await client.GetAsync($"/api/courses/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ForExistingCourse_ReturnsNoContent()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateCourseDto
        {
            InstructorId = Guid.NewGuid(),
            Title = $"Course To Update {Guid.NewGuid()}",
            Description = "Old description for testing",
            Price = 10m,
            Currency = "USD",
            Language = "en",
            Level = CourseLevel.Beginner
        };
        var createResponse = await client.PostAsJsonAsync("/api/courses", createDto);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        Assert.True(createResponse.IsSuccessStatusCode, $"Failed to create course. Body: {createBody}");
        var createdCourse = await ReadAsAsync<CourseDto>(createResponse);

        var updateDto = new UpdateCourseDto
        {
            Title = "Updated Course Title",
            Description = "New description that is long enough",
            Price = 20m,
            Currency = "USD",
            Language = "en",
            Level = CourseLevel.Intermediate
        };

        // Act
        var updateResponse = await client.PutAsJsonAsync($"/api/courses/{createdCourse!.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var getResponse = await client.GetAsync($"/api/courses/{createdCourse.Id}");
        var fetchedCourse = await ReadAsAsync<CourseDto>(getResponse);
        Assert.Equal(updateDto.Title, fetchedCourse!.Title);
        Assert.Equal(updateDto.Description, fetchedCourse.Description);
        Assert.Equal(updateDto.Price, fetchedCourse.Price);
        Assert.Equal(updateDto.Level, fetchedCourse.Level);
    }
}
