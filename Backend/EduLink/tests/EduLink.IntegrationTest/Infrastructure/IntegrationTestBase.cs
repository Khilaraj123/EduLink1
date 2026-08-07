using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EduLink.Application.DTOs.Auth;
using EduLink.IntegrationTest.Infrastructure;

namespace EduLink.IntegrationTest.Infrastructure;

[Collection("Integration")]
public abstract class IntegrationTestBase
{
    protected readonly EduLinkWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected IntegrationTestBase(EduLinkWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    protected static async Task<T?> ReadAsAsync<T>(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    protected async Task<HttpClient> CreateAuthenticatedClientAsync(string role = "Instructor")
    {
        var email = $"test.{Guid.NewGuid():N}@edulink.test";
        var password = "StrongPassword1!";
        
        var registerDto = new RegisterDto
        {
            FullName = "Integration Test User",
            Email = email,
            Password = password,
            ConfirmPassword = password,
            Role = role,
            AcceptTerms = true
        };

        var client = Factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", registerDto);
        response.EnsureSuccessStatusCode();

        var authResponse = await ReadAsAsync<AuthResponseDto>(response);
        if (authResponse == null || string.IsNullOrEmpty(authResponse.AccessToken))
        {
            throw new Exception("Failed to get access token during registration.");
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResponse.AccessToken);
        return client;
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection :
    ICollectionFixture<EduLinkWebApplicationFactory>
{
}
