using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EduLink.IntegrationTest.Infrastructure;

public sealed class EduLinkWebApplicationFactory : WebApplicationFactory<Program>
{
    public static string TestConnectionString { get; } =
        "Host=localhost;Port=5432;Database=eduLinkDb_Test;Username=postgres;Password=admin";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var logFilePath = Path.Combine(
            Path.GetTempPath(),
            "EduLink.IntegrationTest",
            "logs",
            "edulink-.log");

        builder.UseSetting("ConnectionStrings:DefaultConnection", TestConnectionString);
        builder.UseSetting("Logging:FilePath", logFilePath);
        builder.UseEnvironment("Development");
    }
}

[CollectionDefinition("Auth")]
public sealed class AuthCollection :
    ICollectionFixture<EduLinkWebApplicationFactory>
{
}
