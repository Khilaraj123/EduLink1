using EduLink.Application.DTOs.Auth;
using EduLink.Application.Validators.Auth;

namespace EduLink.UnitTest.Validators;

public class LoginValidatorTests
{
    private readonly LoginValidator _validator = new();

    [Fact]
    public void ValidLogin_PassesValidation()
    {
        var dto = new LoginDto
        {
            Email = "student@example.com",
            Password = "password123"
        };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyEmail_FailsValidation()
    {
        var dto = new LoginDto { Email = "", Password = "password123" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginDto.Email));
    }

    [Fact]
    public void InvalidEmailFormat_FailsValidation()
    {
        var dto = new LoginDto { Email = "not-an-email", Password = "password123" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginDto.Email));
    }

    [Fact]
    public void EmptyPassword_FailsValidation()
    {
        var dto = new LoginDto { Email = "student@example.com", Password = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginDto.Password));
    }
}

public class RegisterValidatorTests
{
    private readonly RegisterValidator _validator = new();

    private RegisterDto ValidDto() => new()
    {
        FullName = "John Doe",
        Email = "john.doe@example.com",
        Password = "StrongPass1!",
        ConfirmPassword = "StrongPass1!",
        Role = "Student",
        AcceptTerms = true
    };

    [Fact]
    public void ValidRegistration_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankFullName_FailsValidation(string? fullName)
    {
        var dto = ValidDto() with { FullName = fullName! };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.FullName));
    }

    [Fact]
    public void FullNameExceedingMaxLength_FailsValidation()
    {
        var dto = ValidDto() with { FullName = new string('a', 101) };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.FullName));
    }

    [Fact]
    public void InvalidEmail_FailsValidation()
    {
        var dto = ValidDto() with { Email = "invalid" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.Email));
    }

    [Theory]
    [InlineData("short")]
    [InlineData("alllowercase1!")]
    [InlineData("ALLUPPERCASE1!")]
    [InlineData("NoSpecial1")]
    [InlineData("NoNumber!!")]
    public void WeakPassword_FailsValidation(string password)
    {
        var dto = ValidDto() with { Password = password, ConfirmPassword = password };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.Password));
    }

    [Fact]
    public void MismatchedConfirmPassword_FailsValidation()
    {
        var dto = ValidDto() with { ConfirmPassword = "DifferentPass1!" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.ConfirmPassword));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Admin")]
    [InlineData("Teacher")]
    public void InvalidRole_FailsValidation(string role)
    {
        var dto = ValidDto() with { Role = role };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.Role));
    }

    [Theory]
    [InlineData("Student")]
    [InlineData("Instructor")]
    public void ValidRole_PassesValidation(string role)
    {
        var dto = ValidDto() with { Role = role };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void UnacceptedTerms_FailsValidation()
    {
        var dto = ValidDto() with { AcceptTerms = false };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterDto.AcceptTerms));
    }
}

public class ResetPasswordValidatorTests
{
    private readonly ResetPasswordValidator _validator = new();

    private ResetPasswordDto ValidDto() => new()
    {
        Email = "user@example.com",
        Token = "reset-token",
        NewPassword = "StrongPass1!",
        ConfirmPassword = "StrongPass1!"
    };

    [Fact]
    public void ValidReset_PassesValidation()
    {
        var result = _validator.Validate(ValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void InvalidEmail_FailsValidation()
    {
        var dto = ValidDto() with { Email = "bad-email" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResetPasswordDto.Email));
    }

    [Fact]
    public void BlankToken_FailsValidation()
    {
        var dto = ValidDto() with { Token = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResetPasswordDto.Token));
    }

    [Fact]
    public void WeakNewPassword_FailsValidation()
    {
        var dto = ValidDto() with { NewPassword = "weak", ConfirmPassword = "weak" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResetPasswordDto.NewPassword));
    }

    [Fact]
    public void MismatchedConfirmPassword_FailsValidation()
    {
        var dto = ValidDto() with { ConfirmPassword = "DifferentPass1!" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ResetPasswordDto.ConfirmPassword));
    }
}
