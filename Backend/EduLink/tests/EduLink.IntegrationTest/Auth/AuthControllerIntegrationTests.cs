using System.Net;
using System.Net.Http.Headers;
using EduLink.Application.DTOs.Auth;
using EduLink.IntegrationTest.Infrastructure;

namespace EduLink.IntegrationTest.Auth;

public class AuthControllerIntegrationTests : AuthIntegrationTestBase
{
    public AuthControllerIntegrationTests(EduLinkWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Register_WithValidPayload_ReturnsOkWithTokens()
    {
        var email = UniqueEmail("student");

        var response = await Client.PostAsJsonAsync(
            "/api/auth/register",
            CreateRegisterDto(email));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await ReadAsAsync<AuthResponseDto>(response);

        Assert.NotNull(body);
        Assert.Equal(email, body.Email);
        Assert.Equal("Student", body.Role);
        Assert.Equal("Integration Test User", body.FullName);
        Assert.NotEqual(Guid.Empty, body.UserId);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(body.RefreshToken));
        Assert.True(body.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        var email = UniqueEmail("student");

        var first = await Client.PostAsJsonAsync(
            "/api/auth/register",
            CreateRegisterDto(email));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var second = await Client.PostAsJsonAsync(
            "/api/auth/register",
            CreateRegisterDto(email));

        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidPayload_ReturnsBadRequest()
    {
        var dto = CreateRegisterDto(UniqueEmail("student"));
        dto = dto with { Password = "weak" };

        var response = await Client.PostAsJsonAsync("/api/auth/register", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkWithTokens()
    {
        var email = UniqueEmail("student");
        await RegisterAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginDto { Email = email, Password = ValidPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await ReadAsAsync<AuthResponseDto>(response);

        Assert.NotNull(body);
        Assert.Equal(email, body.Email);
        Assert.Equal("Student", body.Role);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(body.RefreshToken));
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var email = UniqueEmail("student");
        await RegisterAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginDto { Email = email, Password = "WrongPass1!" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ReturnsUnauthorized()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginDto { Email = "nobody@edulink.test", Password = ValidPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithSeededAdminCredentials_ReturnsOk()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginDto { Email = "admin@edulink.com", Password = "Admin@12345!" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await ReadAsAsync<AuthResponseDto>(response);

        Assert.NotNull(body);
        Assert.Equal("Admin", body.Role);
    }

    [Fact]
    public async Task Refresh_WithValidTokens_ReturnsNewTokens()
    {
        var register = await RegisterAsync();

        var response = await Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new TokenResponseDto
            {
                AccessToken = register.AccessToken,
                RefreshToken = register.RefreshToken
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await ReadAsAsync<AuthResponseDto>(response);

        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(body.RefreshToken));
        Assert.NotEqual(register.RefreshToken, body.RefreshToken);
        Assert.Equal(register.UserId, body.UserId);
    }

    [Fact]
    public async Task Refresh_WithInvalidRefreshToken_ReturnsUnauthorized()
    {
        var register = await RegisterAsync();

        var response = await Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new TokenResponseDto
            {
                AccessToken = register.AccessToken,
                RefreshToken = "garbage-token"
            });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithReusedRefreshToken_ReturnsUnauthorized()
    {
        var register = await RegisterAsync();

        var first = await Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new TokenResponseDto
            {
                AccessToken = register.AccessToken,
                RefreshToken = register.RefreshToken
            });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var second = await Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new TokenResponseDto
            {
                AccessToken = register.AccessToken,
                RefreshToken = register.RefreshToken
            });

        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
    }

    [Fact]
    public async Task Logout_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_WithValidToken_ReturnsOk()
    {
        var register = await RegisterAsync();

        var response = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/auth/logout",
            register.AccessToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Logout_RevokesRefreshToken()
    {
        var register = await RegisterAsync();

        var logout = await SendAuthorizedAsync(
            HttpMethod.Post,
            "/api/auth/logout",
            register.AccessToken);

        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);

        var refresh = await Client.PostAsJsonAsync(
            "/api/auth/refresh",
            new TokenResponseDto
            {
                AccessToken = register.AccessToken,
                RefreshToken = register.RefreshToken
            });

        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    private async Task<HttpResponseMessage> SendAuthorizedAsync(
        HttpMethod method,
        string url,
        string accessToken)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
        return await Client.SendAsync(request);
    }
}
