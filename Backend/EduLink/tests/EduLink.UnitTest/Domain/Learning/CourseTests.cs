using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Domain.Learning.Events;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.UnitTest.Domain.Learning;

public class CourseTests
{
    private readonly string _validTitle = "Test Course";
    private readonly string _validSlug = "test-course";
    private readonly string _validDescription = "This is a test course.";
    private readonly Guid _validInstructorId = Guid.NewGuid();
    private readonly Money _validPrice = new Money(99.99m, "USD");
    private readonly CourseLevel _validLevel = CourseLevel.Beginner;
    private readonly bool _validIsPublished = false;

    [Fact]
    public void Constructor_WithValidParameters_CreatesCourse()
    {
        // Act
        var course = new Course(
            _validTitle,
            _validSlug,
            _validDescription,
            _validInstructorId,
            _validPrice,
            _validLevel,
            _validIsPublished);

        // Assert
        Assert.NotNull(course);
        Assert.Equal(_validTitle, course.Title);
        Assert.Equal(_validSlug, course.Slug);
        Assert.Equal(_validDescription, course.Description);
        Assert.Equal(_validInstructorId, course.InstructorId);
        Assert.Equal(_validPrice, course.Price);
        Assert.Equal(_validLevel, course.Level);
        Assert.Equal(CourseStatus.Draft, course.Status);
        
        // Assert domain event
        var domainEvent = Assert.Single(course.DomainEvents);
        Assert.IsType<CourseCreatedEvent>(domainEvent);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidTitle_ThrowsDomainException(string? invalidTitle)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new Course(invalidTitle!, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished));
        Assert.Equal("Course title is required.", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullPrice_ThrowsDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, null!, _validLevel, _validIsPublished));
        Assert.Equal("Price is required.", exception.Message);
    }

    [Fact]
    public void Publish_WithoutSections_ThrowsDomainException()
    {
        // Arrange
        var course = new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => course.Publish());
        Assert.Equal("Course must have at least one section before publishing.", exception.Message);
    }

    [Fact]
    public void Archive_ChangesStatusToArchivedAndRaisesEvent()
    {
        // Arrange
        var course = new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished);
        course.ClearDomainEvents();

        // Act
        course.Archive();

        // Assert
        Assert.Equal(CourseStatus.Archived, course.Status);
        
        var domainEvent = Assert.Single(course.DomainEvents);
        Assert.IsType<CourseArchivedEvent>(domainEvent);
    }

    [Fact]
    public void Archive_AlreadyArchived_ThrowsDomainException()
    {
        // Arrange
        var course = new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished);
        course.Archive();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => course.Archive());
        Assert.Equal("Course is already archived.", exception.Message);
    }

    [Fact]
    public void AddSection_ToArchivedCourse_ThrowsDomainException()
    {
        // Arrange
        var course = new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished);
        course.Archive();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => course.AddSection("Test Section", 1));
        Assert.Equal("Cannot add sections to an archived course.", exception.Message);
    }

    [Fact]
    public void AddSection_WithExistingOrderIndex_ThrowsDomainException()
    {
        // Arrange
        var course = new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished);
        course.AddSection("Section 1", 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => course.AddSection("Section 2", 1));
        Assert.Equal("A section with order index 1 already exists.", exception.Message);
    }

    [Fact]
    public void AddReview_ToUnpublishedCourse_ThrowsDomainException()
    {
        // Arrange
        var course = new Course(_validTitle, _validSlug, _validDescription, _validInstructorId, _validPrice, _validLevel, _validIsPublished);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => course.AddReview(Guid.NewGuid(), 5, "Great!"));
        Assert.Equal("Cannot review an unpublished course.", exception.Message);
    }
}
