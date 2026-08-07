using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.UnitTest.Domain.Learning;

public class SectionTests
{
    private Course CreateTestCourse()
    {
        return new Course(
            "Test Course", 
            "test-course", 
            "Description", 
            Guid.NewGuid(), 
            new Money(10, "USD"), 
            CourseLevel.Beginner, 
            false);
    }

    [Fact]
    public void UpdateTitle_WithValidTitle_UpdatesTitle()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Initial Title", 1);
        var newTitle = "Updated Title";

        // Act
        section.UpdateTitle(newTitle);

        // Assert
        Assert.Equal(newTitle, section.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateTitle_WithInvalidTitle_ThrowsDomainException(string? invalidTitle)
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Initial Title", 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => section.UpdateTitle(invalidTitle!));
        Assert.Equal("Section title is required.", exception.Message);
    }

    [Fact]
    public void Reorder_WithValidIndex_UpdatesOrderIndex()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Section 1", 1);
        var newIndex = 5;

        // Act
        section.Reorder(newIndex);

        // Assert
        Assert.Equal(newIndex, section.OrderIndex);
    }

    [Fact]
    public void Reorder_WithNegativeIndex_ThrowsDomainException()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Section 1", 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => section.Reorder(-1));
        Assert.Equal("Order index cannot be negative.", exception.Message);
    }

    [Fact]
    public void AddLesson_WithValidData_AddsLessonAndReturnsIt()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Section 1", 1);

        // Act
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Assert
        Assert.NotNull(lesson);
        Assert.Equal("Lesson 1", lesson.Title);
        Assert.Single(section.Lessons);
        Assert.Equal(lesson, section.Lessons.First());
    }

    [Fact]
    public void AddLesson_WithExistingOrderIndex_ThrowsDomainException()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Section 1", 1);
        section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
            section.AddLesson("Lesson 2", LessonType.Text, 1, 600, false, "content", null));
        Assert.Equal("A lesson with order index 1 already exists.", exception.Message);
    }

    [Fact]
    public void RemoveLesson_WithExistingId_RemovesLesson()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Section 1", 1);
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act
        section.RemoveLesson(lesson.Id);

        // Assert
        Assert.Empty(section.Lessons);
    }

    [Fact]
    public void RemoveLesson_WithNonExistingId_ThrowsDomainException()
    {
        // Arrange
        var course = CreateTestCourse();
        var section = course.AddSection("Section 1", 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => section.RemoveLesson(Guid.NewGuid()));
        Assert.Equal("Lesson not found.", exception.Message);
    }
}
