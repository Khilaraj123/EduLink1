using System.Net;
using EduLink.Application.DTOs.Auth;
using EduLink.IntegrationTest.Infrastructure;

namespace EduLink.IntegrationTest.Auth;

public class PasswordControllerIntegrationTests : AuthIntegrationTestBase
{
    public PasswordControllerIntegrationTests(EduLinkWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task ForgotPassword_WithExistingUser_ReturnsOk()
    {
        var email = UniqueEmail("student");
        await RegisterAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/password/forgot",
            new ForgotPasswordDto { Email = email });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ForgotPassword_WithUnknownEmail_StillReturnsOk()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/password/forgot",
            new ForgotPasswordDto { Email = "nobody@edulink.test" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ForgotPassword_WithInvalidEmailFormat_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/password/forgot",
            new ForgotPasswordDto { Email = "not-an-email" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_WithValidToken_ReturnsOk_AndAllowsLoginWithNewPassword()
    {
        var email = UniqueEmail("student");
        await RegisterAsync(email);

        var resetToken = await GeneratePasswordResetTokenAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/password/reset",
            new ResetPasswordDto
            {
                Email = email,
                Token = resetToken,
                NewPassword = "NewStrongPass2@",
                ConfirmPassword = "NewStrongPass2@"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var login = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginDto { Email = email, Password = "NewStrongPass2@" });

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_WithInvalidToken_ReturnsBadRequest()
    {
        var email = UniqueEmail("student");
        await RegisterAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/password/reset",
            new ResetPasswordDto
            {
                Email = email,
                Token = "invalid-reset-token",
                NewPassword = "NewStrongPass2@",
                ConfirmPassword = "NewStrongPass2@"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_WithBlankToken_ReturnsBadRequest()
    {
        var email = UniqueEmail("student");
        await RegisterAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/password/reset",
            new ResetPasswordDto
            {
                Email = email,
                Token = "",
                NewPassword = "NewStrongPass2@",
                ConfirmPassword = "NewStrongPass2@"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_WithUnknownEmail_ReturnsBadRequest()
    {
        var resetToken = await GeneratePasswordResetTokenAsync("admin@edulink.com");

        var response = await Client.PostAsJsonAsync(
            "/api/password/reset",
            new ResetPasswordDto
            {
                Email = "ghost@edulink.test",
                Token = resetToken,
                NewPassword = "NewStrongPass2@",
                ConfirmPassword = "NewStrongPass2@"
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
