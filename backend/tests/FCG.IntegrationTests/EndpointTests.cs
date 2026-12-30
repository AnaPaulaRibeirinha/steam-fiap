using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FCG.Application;
using FCG.Domain;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FCG.IntegrationTests;

public class EndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/api/v1/games", HttpStatusCode.OK)]
    [InlineData("/api/v1/games/00000000-0000-0000-0000-000000000001", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/purchases/me", HttpStatusCode.Unauthorized)]
    [InlineData("/api/games", HttpStatusCode.NotFound)]
    public async Task RotasSemToken(string path, HttpStatusCode expected)
    {
        using var client = factory.CreateClient();
        Assert.Equal(expected, (await client.GetAsync(path)).StatusCode);
    }

    [Fact]
    public async Task Swagger_ExpoeRotasVersionadas()
    {
        using var client = factory.CreateClient();
        var doc = await client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var paths = doc.GetProperty("paths");
        Assert.True(paths.TryGetProperty("/api/v1/auth/register", out _));
        Assert.All(paths.EnumerateObject(), path => Assert.StartsWith("/api/v1/", path.Name));
    }

    [Fact]
    public async Task Login_SemSenha_RetornaProblemDetails()
    {
        using var client = factory.CreateClient();
        var result = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "test@example.org" });
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Equal("application/problem+json", result.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Catalogo_ValidaPrecoPerfilESessao()
    {
        var user = User.Create(Name.Create("Admin Teste"), Email.Create("test@example.org"), "hash", UserRole.Administrator);
        var repository = Substitute.For<IUserRepository>();
        repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        using var app = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton(repository)));
        using var client = app.CreateClient();
        using var scope = app.Services.CreateScope();
        var tokens = scope.ServiceProvider.GetRequiredService<ITokenService>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", tokens.Generate(user).Token);

        var game = new { title = "Jogo", description = "Teste", price = 0, category = "Adventure" };
        var invalid = await client.PostAsJsonAsync("/api/v1/games", game with { price = -1 });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        var result = await client.PostAsJsonAsync("/api/v1/games", game);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        var saved = await client.GetFromJsonAsync<JsonElement>(result.Headers.Location);
        Assert.Equal("Adventure", saved.GetProperty("category").GetString());

        user.ChangeRole(UserRole.User);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/users")).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", tokens.Generate(user).Token);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/v1/games", game)).StatusCode);
        user.Deactivate();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData("http://localhost:5173", true)]
    [InlineData("https://invalid.example", false)]
    public async Task Cors_RestringeOrigens(string origin, bool allowed)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("Origin", origin);
        var result = await client.GetAsync("/api/v1/games");
        Assert.Equal(allowed, result.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Compra_UsaIdentidadeDoTokenEPrecoDoCatalogo()
    {
        var user = User.Create(Name.Create("Player Teste"), Email.Create("player@example.org"), "hash");
        var repository = Substitute.For<IUserRepository>();
        repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        repository.ExistsAsync(user.Id, Arg.Any<CancellationToken>()).Returns(true);
        using var app = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton(repository)));
        using var client = app.CreateClient();
        using var scope = app.Services.CreateScope();
        var token = scope.ServiceProvider.GetRequiredService<ITokenService>().Generate(user);
        client.DefaultRequestHeaders.Authorization = new("Bearer", token.Token);
        var game = await scope.ServiceProvider.GetRequiredService<IGameService>().CreateAsync(
            new CreateGameRequest { Title = "Jogo", Description = "Teste", Price = 49.90m }, default);

        var otherId = Guid.NewGuid();
        var body = new { gameId = game.Id, userId = otherId, amount = 0 };
        var result = await client.PostAsJsonAsync("/api/v1/purchases", body);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        var history = await client.GetFromJsonAsync<PurchaseResponse[]>("/api/v1/purchases/me");
        var purchase = Assert.Single(history!);
        Assert.Equal(user.Id, purchase.UserId);
        Assert.Equal(game.Price, purchase.Amount);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/v1/purchases/user/{otherId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/v1/purchases", body)).StatusCode);
    }
}
