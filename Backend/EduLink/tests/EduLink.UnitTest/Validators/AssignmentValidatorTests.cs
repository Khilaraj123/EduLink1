using EduLink.Application.DTOs.Assignment;
using EduLink.Application.Validators.Assignment;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.UnitTest.Validators;

public class CreateAssignmentValidatorTests
{
    private readonly CreateAssignmentValidator _validator = new();

    private CreateAssignmentDto ValidDto() => new()
    {
        ClassroomId = Guid.NewGuid(),
        Title = "Essay",
        DueDate = DateTime.UtcNow.AddDays(7),
        MaxScore = 100
    };

    [Fact]
    public void ValidAssignment_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyClassroomId_FailsValidation()
    {
        var dto = ValidDto() with { ClassroomId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAssignmentDto.ClassroomId));
    }

    [Fact]
    public void BlankTitle_FailsValidation()
    {
        var dto = ValidDto() with { Title = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAssignmentDto.Title));
    }

    [Fact]
    public void TitleOver200Characters_FailsValidation()
    {
        var dto = ValidDto() with { Title = new string('a', 201) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAssignmentDto.Title));
    }

    [Fact]
    public void PastDueDate_FailsValidation()
    {
        var dto = ValidDto() with { DueDate = DateTime.UtcNow.AddDays(-1) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAssignmentDto.DueDate));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void NonPositiveMaxScore_FailsValidation(decimal maxScore)
    {
        var dto = ValidDto() with { MaxScore = maxScore };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAssignmentDto.MaxScore));
    }
}

public class GradeSubmissionValidatorTests
{
    private readonly GradeSubmissionValidator _validator = new();

    private GradeSubmissionDto ValidDto() => new()
    {
        SubmissionId = Guid.NewGuid(),
        Score = 85,
        Feedback = "Well done."
    };

    [Fact]
    public void ValidGrade_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptySubmissionId_FailsValidation()
    {
        var dto = ValidDto() with { SubmissionId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GradeSubmissionDto.SubmissionId));
    }

    [Fact]
    public void NegativeScore_FailsValidation()
    {
        var dto = ValidDto() with { Score = -1 };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GradeSubmissionDto.Score));
    }

    [Fact]
    public void ZeroScore_PassesValidation()
    {
        var dto = ValidDto() with { Score = 0 };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void FeedbackOver1000Characters_FailsValidation()
    {
        var dto = ValidDto() with { Feedback = new string('a', 1001) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GradeSubmissionDto.Feedback));
    }

    [Fact]
    public void BlankFeedback_PassesValidation()
    {
        var dto = ValidDto() with { Feedback = "" };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }
}

public class SubmitAssignmentValidatorTests
{
    private readonly SubmitAssignmentValidator _validator = new();

    private CreateSubmissionDto ValidDto() => new()
    {
        AssignmentId = Guid.NewGuid(),
        StudentId = Guid.NewGuid(),
        ContentType = SubmissionType.FileUrl,
        Content = "https://example.com/submission.pdf",
        TextContent = new string('a', 100)
    };

    [Fact]
    public void ValidSubmission_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyAssignmentId_FailsValidation()
    {
        var dto = ValidDto() with { AssignmentId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSubmissionDto.AssignmentId));
    }

    [Fact]
    public void EmptyStudentId_FailsValidation()
    {
        var dto = ValidDto() with { StudentId = Guid.Empty };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSubmissionDto.StudentId));
    }

    [Fact]
    public void ShortTextContent_FailsValidation()
    {
        var dto = ValidDto() with { TextContent = new string('a', 99) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSubmissionDto.TextContent));
    }

    [Fact]
    public void EmptyContent_FailsValidation()
    {
        var dto = ValidDto() with { Content = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSubmissionDto.Content));
    }
}
