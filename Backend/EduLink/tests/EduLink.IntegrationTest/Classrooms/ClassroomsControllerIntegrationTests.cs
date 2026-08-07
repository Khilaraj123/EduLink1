using System.Net;
using System.Net.Http.Json;
using EduLink.Application.DTOs.Classroom;
using EduLink.IntegrationTest.Infrastructure;

namespace EduLink.IntegrationTest.Classrooms;

public class ClassroomsControllerIntegrationTests : IntegrationTestBase
{
    public ClassroomsControllerIntegrationTests(EduLinkWebApplicationFactory factory) 
        : base(factory)
    {
    }

    [Fact]
    public async Task Create_WithValidDto_ReturnsCreated()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateClassroomDto
        {
            Name = $"Integration Test Classroom {Guid.NewGuid()}",
            Description = "A classroom for integration testing",
            InstructorId = Guid.NewGuid() // The real API might extract this from token, but passing it as required
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/classroom", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdClassroom = await ReadAsAsync<ClassroomDto>(response);
        Assert.NotNull(createdClassroom);
        Assert.NotEqual(Guid.Empty, createdClassroom.Id);
        Assert.Equal(createDto.Name, createdClassroom.Name);
        Assert.Equal(createDto.Description, createdClassroom.Description);
        Assert.True(createdClassroom.IsActive);
    }

    [Fact]
    public async Task GetById_ForExistingClassroom_ReturnsOk()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateClassroomDto
        {
            Name = $"Get By Id Classroom {Guid.NewGuid()}",
            Description = "Testing GetById",
            InstructorId = Guid.NewGuid()
        };
        var createResponse = await client.PostAsJsonAsync("/api/classroom", createDto);
        var createdClassroom = await ReadAsAsync<ClassroomDto>(createResponse);

        // Act
        var getResponse = await client.GetAsync($"/api/classroom/{createdClassroom!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetchedClassroom = await ReadAsAsync<ClassroomDto>(getResponse);
        Assert.NotNull(fetchedClassroom);
        Assert.Equal(createdClassroom.Id, fetchedClassroom.Id);
        Assert.Equal(createDto.Name, fetchedClassroom.Name);
    }

    [Fact]
    public async Task GetById_ForNonExistingClassroom_ReturnsNotFound()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();

        // Act
        var response = await client.GetAsync($"/api/classroom/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ForExistingClassroom_ReturnsNoContent()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync("Instructor");
        var createDto = new CreateClassroomDto
        {
            Name = $"Classroom To Delete {Guid.NewGuid()}",
            Description = "Testing Delete",
            InstructorId = Guid.NewGuid()
        };
        var createResponse = await client.PostAsJsonAsync("/api/classroom", createDto);
        var createdClassroom = await ReadAsAsync<ClassroomDto>(createResponse);

        // Act
        var deleteResponse = await client.DeleteAsync($"/api/classroom/{createdClassroom!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await client.GetAsync($"/api/classroom/{createdClassroom.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
