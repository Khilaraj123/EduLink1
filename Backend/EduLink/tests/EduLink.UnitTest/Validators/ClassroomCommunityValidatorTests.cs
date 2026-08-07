using EduLink.Application.DTOs.Classroom;
using EduLink.Application.DTOs.Community;
using EduLink.Application.Validators.Classroom;
using EduLink.Application.Validators.Community;

namespace EduLink.UnitTest.Validators;

public class CreateClassroomValidatorTests
{
    private readonly CreateClassroomValidator _validator = new();

    [Fact]
    public void ValidName_PassesValidation()
    {
        var dto = new CreateClassroomDto { Name = "Mathematics 101" };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankName_FailsValidation(string? name)
    {
        var dto = new CreateClassroomDto { Name = name! };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateClassroomDto.Name));
    }

    [Fact]
    public void NameShorterThanFiveCharacters_FailsValidation()
    {
        var dto = new CreateClassroomDto { Name = "Math" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateClassroomDto.Name));
    }

    [Fact]
    public void FiveCharacterName_PassesValidation()
    {
        var dto = new CreateClassroomDto { Name = "Maths" };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }
}

public class CreateAnswerValidatorTests
{
    private readonly CreateAnswerValidator _validator = new();

    private CreateAnswerDto ValidDto() => new()
    {
        QuestionId = Guid.NewGuid(),
        UserId = Guid.NewGuid(),
        Content = "An answer."
    };

    [Fact]
    public void ValidAnswer_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyQuestionId_FailsValidation()
    {
        var dto = ValidDto() with { QuestionId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAnswerDto.QuestionId));
    }

    [Fact]
    public void EmptyContent_FailsValidation()
    {
        var dto = ValidDto() with { Content = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAnswerDto.Content));
    }

    [Fact]
    public void EmptyUserId_FailsValidation()
    {
        var dto = ValidDto() with { UserId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAnswerDto.UserId));
    }
}

public class CreateQuestionValidatorTests
{
    private readonly CreateQuestionValidator _validator = new();

    private CreateQuestionDto ValidDto() => new()
    {
        UserId = Guid.NewGuid(),
        Title = "How does async work?",
        Content = "Please explain asynchronous programming with examples."
    };

    [Fact]
    public void ValidQuestion_PassesValidation()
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
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateQuestionDto.Title));
    }

    [Fact]
    public void TitleOver200Characters_FailsValidation()
    {
        var dto = ValidDto() with { Title = new string('a', 201) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateQuestionDto.Title));
    }

    [Fact]
    public void ContentShorterThanTenCharacters_FailsValidation()
    {
        var dto = ValidDto() with { Content = "short" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateQuestionDto.Content));
    }

    [Fact]
    public void EmptyUserId_FailsValidation()
    {
        var dto = ValidDto() with { UserId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateQuestionDto.UserId));
    }
}
