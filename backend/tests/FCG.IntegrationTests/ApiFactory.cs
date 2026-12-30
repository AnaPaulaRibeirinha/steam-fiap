using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FCG.IntegrationTests;

/// <summary>Sobe a API em memória para os testes de integração.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Os testes não sobem banco: não aplica migrations nem seed.
        builder.UseSetting("Jwt:Key", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)));
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=localhost;Database=fcg_test");
        builder.UseSetting("Database:ApplyMigrationsOnStartup", "false");
    }
}
