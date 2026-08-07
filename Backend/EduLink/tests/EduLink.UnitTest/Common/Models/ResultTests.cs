using EduLink.Application.Common.Models;

namespace EduLink.UnitTest.Common.Models;

public class ResultTests
{
    [Fact]
    public void Success_SetsSucceededTrue_AndHasNoErrors()
    {
        var result = Result.Success();

        Assert.True(result.Succeeded);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Failure_WithSingleError_SetsSucceededFalse_AndAddsError()
    {
        var error = Error.Failure("NOT_FOUND", "Item not found.");

        var result = Result.Failure(error);

        Assert.False(result.Succeeded);
        var single = Assert.Single(result.Errors);
        Assert.Same(error, single);
    }

    [Fact]
    public void Failure_WithMultipleErrors_AddsAllErrors()
    {
        var errors = new[]
        {
            Error.Failure("E1", "First."),
            Error.Failure("E2", "Second."),
            Error.Failure("E3", "Third.")
        };

        var result = Result.Failure(errors);

        Assert.False(result.Succeeded);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void Failure_WithParams_AddsAllErrors()
    {
        var result = Result.Failure(
            Error.Failure("E1", "First."),
            Error.Failure("E2", "Second."));

        Assert.False(result.Succeeded);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Failure_WithEmptyCollection_HasNoErrors()
    {
        var result = Result.Failure(Array.Empty<Error>());

        Assert.False(result.Succeeded);
        Assert.Empty(result.Errors);
    }
}

public class ResultGenericTests
{
    [Fact]
    public void Success_SetsSucceeded_AndReturnsData()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.Succeeded);
        Assert.Equal(42, result.Data);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Success_WithNullData_IsAllowed()
    {
        var result = Result<string?>.Success(null);

        Assert.True(result.Succeeded);
        Assert.Null(result.Data);
    }

    [Fact]
    public void Failure_SetsSucceededFalse_AndClearsData()
    {
        var error = Error.Failure("ERR", "Something failed.");

        var result = Result<string>.Failure(error);

        Assert.False(result.Succeeded);
        Assert.Null(result.Data);
        var single = Assert.Single(result.Errors);
        Assert.Same(error, single);
    }

    [Fact]
    public void Failure_WithEnumerable_AddsAllErrors()
    {
        var errors = new[]
        {
            Error.Failure("E1", "First."),
            Error.Failure("E2", "Second.")
        };

        var result = Result<string>.Failure(errors);

        Assert.False(result.Succeeded);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Failure_DoesNotLeakErrorsIntoGenericErrorsList()
    {
        var nonGeneric = Result.Failure(Error.Failure("N1", "Non generic."));

        var generic = Result<string>.Failure(Error.Failure("G1", "Generic."));

        Assert.Single(nonGeneric.Errors);
        Assert.Single(generic.Errors);
    }
}

public class ErrorTests
{
    [Fact]
    public void Failure_SetsCodeAndMessage()
    {
        var error = Error.Failure("CODE", "A message.");

        Assert.Equal("CODE", error.Code);
        Assert.Equal("A message.", error.Message);
        Assert.Null(error.Field);
    }

    [Fact]
    public void Validation_SetsValidationCodeFieldAndMessage()
    {
        var error = Error.Validation("email", "Email is required.");

        Assert.Equal("Validation", error.Code);
        Assert.Equal("email", error.Field);
        Assert.Equal("Email is required.", error.Message);
    }

    [Fact]
    public void Error_HasEditableProperties()
    {
        var error = new Error();

        error.Code = "C";
        error.Message = "M";
        error.Field = "F";

        Assert.Equal("C", error.Code);
        Assert.Equal("M", error.Message);
        Assert.Equal("F", error.Field);
    }
}
