using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EduLink.Application.DTOs.Auth;
using EduLink.Domain.Identity.Aggregates;
using EduLink.IntegrationTest.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EduLink.IntegrationTest.Auth;

[Collection("Auth")]
public abstract class AuthIntegrationTestBase
{
    protected const string ValidPassword = "StrongPass1!";

    protected readonly EduLinkWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected AuthIntegrationTestBase(EduLinkWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    protected static string UniqueEmail(string prefix = "student") =>
        $"{prefix}.{Guid.NewGuid():N}@edulink.test";

    protected static RegisterDto CreateRegisterDto(
        string email,
        string password = ValidPassword) =>
        new()
        {
            FullName = "Integration Test User",
            Email = email,
            Password = password,
            ConfirmPassword = password,
            Role = "Student",
            AcceptTerms = true
        };

    protected static Task<HttpResponseMessage> PostJsonAsync<T>(
        HttpClient client,
        string url,
        T payload) =>
        client.PostAsJsonAsync(url, payload);

    protected static async Task<T?> ReadAsAsync<T>(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    protected async Task<AuthResponseDto> RegisterAsync(string? email = null)
    {
        email ??= UniqueEmail();

        var response = await Client.PostAsJsonAsync(
            "/api/auth/register",
            CreateRegisterDto(email));

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);

        return await ReadAsAsync<AuthResponseDto>(response)
            ?? throw new InvalidOperationException("Register response was empty.");
    }

    protected async Task<string> GeneratePasswordResetTokenAsync(string email)
    {
        using var scope = Factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        return await userManager.GeneratePasswordResetTokenAsync(user!);
    }
}
