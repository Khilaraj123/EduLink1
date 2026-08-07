using EduLink.Application.Common.Exceptions;

namespace EduLink.UnitTest.Common.Exceptions;

public class ValidationExceptionTests
{
    [Fact]
    public void DefaultConstructor_UsesDefaultMessageAndEmptyErrors()
    {
        var ex = new ValidationException();

        Assert.Equal("One or more validation errors occoured.", ex.Message);
        Assert.Empty(ex.Errors);
    }

    [Fact]
    public void ParameterizedConstructor_StoresErrorsAndDefaultMessage()
    {
        var errors = new Dictionary<string, string[]>
        {
            { "Email", new[] { "Email is required." } }
        };

        var ex = new ValidationException(errors);

        Assert.Equal("One or more validation failures occurred.", ex.Message);
        Assert.Same(errors, ex.Errors);
    }
}

public class UnauthorizedExceptionTests
{
    [Fact]
    public void DefaultConstructor_UsesDefaultMessage()
    {
        var ex = new UnauthorizedException();

        Assert.Equal("User is not authorized.", ex.Message);
    }

    [Fact]
    public void ParameterizedConstructor_UsesProvidedMessage()
    {
        var ex = new UnauthorizedException("Token has expired.");

        Assert.Equal("Token has expired.", ex.Message);
    }
}

public class NotFoundExceptionTests
{
    [Fact]
    public void NameAndKeyConstructor_FormatsMessage()
    {
        var ex = new NotFoundException("Course", Guid.Parse("11111111-1111-1111-1111-111111111111"));

        Assert.Equal(
            "Course with identifier 11111111-1111-1111-1111-111111111111 was not found.",
            ex.Message);
    }

    [Fact]
    public void MessageConstructor_UsesProvidedMessage()
    {
        var ex = new NotFoundException("Custom message.");

        Assert.Equal("Custom message.", ex.Message);
    }
}

public class ForbiddenAccessExceptionTests
{
    [Fact]
    public void DefaultConstructor_UsesDefaultMessage()
    {
        var ex = new ForbiddenAccessException();

        Assert.Equal("You donot have permission to perform this action.", ex.Message);
    }

    [Fact]
    public void ParameterizedConstructor_UsesProvidedMessage()
    {
        var ex = new ForbiddenAccessException("Access denied.");

        Assert.Equal("Access denied.", ex.Message);
    }
}

public class ConflictExceptionTests
{
    [Fact]
    public void DefaultConstructor_UsesDefaultFrameworkMessage()
    {
        var ex = new ConflictException();

        Assert.False(string.IsNullOrEmpty(ex.Message));
        Assert.Contains("ConflictException", ex.Message);
    }

    [Fact]
    public void MessageConstructor_UsesProvidedMessage()
    {
        var ex = new ConflictException("Email already registered.");

        Assert.Equal("Email already registered.", ex.Message);
    }

    [Fact]
    public void MessageAndInnerExceptionConstructor_SetsInnerException()
    {
        var inner = new InvalidOperationException("root cause");

        var ex = new ConflictException("Conflict.", inner);

        Assert.Equal("Conflict.", ex.Message);
        Assert.Same(inner, ex.InnerException);
    }
}
