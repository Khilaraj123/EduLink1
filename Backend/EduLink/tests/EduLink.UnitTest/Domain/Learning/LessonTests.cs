using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Domain.Learning.Events;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.UnitTest.Domain.Learning;

public class LessonTests
{
    private Section CreateTestSection()
    {
        var course = new Course(
            "Test Course", 
            "test-course", 
            "Description", 
            Guid.NewGuid(), 
            new Money(10, "USD"), 
            CourseLevel.Beginner, 
            false);
        return course.AddSection("Test Section", 1);
    }

    [Fact]
    public void AddLesson_VideoTypeWithMissingUrl_ThrowsDomainException()
    {
        // Arrange
        var section = CreateTestSection();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
            section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, "Some content", null));
        Assert.Equal("Video URL is required for video lessons.", exception.Message);
    }

    [Fact]
    public void AddLesson_TextTypeWithMissingContent_ThrowsDomainException()
    {
        // Arrange
        var section = CreateTestSection();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
            section.AddLesson("Lesson 1", LessonType.Text, 1, 300, false, null, "http://video.com"));
        Assert.Equal("Content is required for text lessons.", exception.Message);
    }

    [Fact]
    public void AddLesson_WithNegativeDuration_ThrowsDomainException()
    {
        // Arrange
        var section = CreateTestSection();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
            section.AddLesson("Lesson 1", LessonType.Text, 1, -1, false, "Content", null));
        Assert.Equal("Duration cannot be negative.", exception.Message);
    }

    [Fact]
    public void UpdateContent_WithValidVideoUrl_UpdatesContent()
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act
        lesson.UpdateContent(null, "http://newvideo.com");

        // Assert
        Assert.Equal("http://newvideo.com", lesson.VideoUrl);
    }

    [Fact]
    public void UpdateContent_VideoTypeWithMissingUrl_ThrowsDomainException()
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => lesson.UpdateContent(null, ""));
        Assert.Equal("Video URL is required for video lessons.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesDetails()
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act
        lesson.UpdateDetails("Updated Lesson", 600, true);

        // Assert
        Assert.Equal("Updated Lesson", lesson.Title);
        Assert.Equal(600, lesson.DurationInSeconds);
        Assert.True(lesson.IsFree);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateDetails_WithInvalidTitle_ThrowsDomainException(string? invalidTitle)
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => lesson.UpdateDetails(invalidTitle!, 300, false));
        Assert.Equal("Lesson title is required.", exception.Message);
    }

    [Fact]
    public void Reorder_WithValidIndex_UpdatesOrderIndex()
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act
        lesson.Reorder(5);

        // Assert
        Assert.Equal(5, lesson.OrderIndex);
    }

    [Fact]
    public void Complete_WithValidUserId_AddsLessonCompletedEvent()
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");
        var userId = Guid.NewGuid();

        // Act
        lesson.Complete(userId);

        // Assert
        var domainEvent = Assert.Single(lesson.DomainEvents);
        var completedEvent = Assert.IsType<LessonCompletedEvent>(domainEvent);
        Assert.Equal(lesson.Id, completedEvent.LessonId);
        Assert.Equal(userId, completedEvent.UserId);
    }

    [Fact]
    public void Complete_WithEmptyUserId_ThrowsDomainException()
    {
        // Arrange
        var section = CreateTestSection();
        var lesson = section.AddLesson("Lesson 1", LessonType.Video, 1, 300, false, null, "http://video.com");

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => lesson.Complete(Guid.Empty));
        Assert.Equal("User is required.", exception.Message);
    }
}
