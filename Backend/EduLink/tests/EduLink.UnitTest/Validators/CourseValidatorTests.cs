using EduLink.Application.DTOs.Course;
using EduLink.Application.Validators.Course;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.UnitTest.Validators;

public class CreateCourseValidatorTests
{
    private readonly CreateCourseValidator _validator = new();

    private CreateCourseDto ValidDto() => new()
    {
        InstructorId = Guid.NewGuid(),
        Title = "C# Fundamentals",
        Description = "A complete course covering the basics of C# programming.",
        Price = 49.99m,
        Language = "English",
        Level = CourseLevel.Beginner
    };

    [Fact]
    public void ValidCourse_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyInstructorId_FailsValidation()
    {
        var dto = ValidDto() with { InstructorId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCourseDto.InstructorId));
    }

    [Fact]
    public void BlankTitle_FailsValidation()
    {
        var dto = ValidDto() with { Title = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCourseDto.Title));
    }

    [Fact]
    public void TitleOver200Characters_FailsValidation()
    {
        var dto = ValidDto() with { Title = new string('a', 201) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCourseDto.Title));
    }

    [Fact]
    public void DescriptionShorterThanTwentyCharacters_FailsValidation()
    {
        var dto = ValidDto() with { Description = "Too short" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCourseDto.Description));
    }

    [Fact]
    public void NegativePrice_FailsValidation()
    {
        var dto = ValidDto() with { Price = -1m };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCourseDto.Price));
    }

    [Fact]
    public void ZeroPrice_PassesValidation()
    {
        var dto = ValidDto() with { Price = 0m };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void BlankLanguage_FailsValidation()
    {
        var dto = ValidDto() with { Language = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateCourseDto.Language));
    }
}

public class UpdateCourseValidatorTests
{
    private readonly UpdateCourseValidator _validator = new();

    private UpdateCourseDto ValidDto() => new()
    {
        Title = "C# Fundamentals",
        Description = "A complete course covering the basics of C# programming.",
        Price = 59.99m,
        Language = "English",
        Level = CourseLevel.Intermediate
    };

    [Fact]
    public void ValidCourse_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void BlankTitle_FailsValidation()
    {
        var dto = ValidDto() with { Title = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateCourseDto.Title));
    }

    [Fact]
    public void ShortDescription_FailsValidation()
    {
        var dto = ValidDto() with { Description = "short" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateCourseDto.Description));
    }

    [Fact]
    public void NegativePrice_FailsValidation()
    {
        var dto = ValidDto() with { Price = -5m };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateCourseDto.Price));
    }

    [Fact]
    public void BlankLanguage_FailsValidation()
    {
        var dto = ValidDto() with { Language = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateCourseDto.Language));
    }
}

public class PublishCourseValidatorTests
{
    private readonly PublishCourseValidator _validator = new();

    [Fact]
    public void NonEmptyGuid_PassesValidation()
    {
        var result = _validator.Validate(Guid.NewGuid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyGuid_FailsValidation()
    {
        var result = _validator.Validate(Guid.Empty);

        Assert.False(result.IsValid);
    }
}
