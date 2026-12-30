using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using FCG.Application;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FCG.IntegrationTests;

public sealed class HybridFactAttribute : FactAttribute
{
    public HybridFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FCG_TEST_POSTGRES")) ||
            string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FCG_TEST_MONGO")))
            Skip = "Informe FCG_TEST_POSTGRES e FCG_TEST_MONGO para bancos exclusivos de teste.";
    }
}

public sealed class HybridPersistenceTests
{
    [HybridFact]
    public async Task CompraConcorrente_PersisteUmaVezEPreservaHistoricoAposDesativacao()
    {
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
        var id = Guid.NewGuid().ToString("N");
        var email = $"admin-{id}@example.org";
        var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(20)) + "a1!";
        var key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var pg = new Npgsql.NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("FCG_TEST_POSTGRES"));
        var mongo = new MongoDB.Driver.MongoUrl(Environment.GetEnvironmentVariable("FCG_TEST_MONGO"));
        Assert.EndsWith("_test", pg.Database);
        Assert.EndsWith("_test", mongo.DatabaseName);

        // Uma base nova por execução permite testar o seed e a aplicação de todas as migrations.
        pg.Database = $"fcg_{id}_test";
        var database = new MongoDB.Driver.MongoUrlBuilder(mongo.ToString()) { DatabaseName = pg.Database };
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", pg.ConnectionString);
            builder.UseSetting("ConnectionStrings:MongoDb", database.ToString());
            builder.UseSetting("Jwt:Key", key);
            builder.UseSetting("AdminSeed:Email", email);
            builder.UseSetting("AdminSeed:Password", password);
            builder.UseSetting("Database:ApplyMigrationsOnStartup", "true");
            builder.UseSetting("Database:EnsureCatalogIndexes", "true");
        });

        try
        {
            using var client = factory.CreateClient();
            var login = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
            var token = await login.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<LoginResponse>(json);
            client.DefaultRequestHeaders.Authorization = new("Bearer", token!.AccessToken);
            var body = new { title = "Ação no espaço", description = "Teste", price = 49.90m,
                category = "Adventure", releaseDate = "2026-01-01T12:00:00-03:00" };
            var created = await client.PostAsJsonAsync("/api/v1/games", body);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            var game = await client.GetFromJsonAsync<GameResponse>(created.Headers.Location, json);
            Assert.Equal("acao-no-espaco", game!.Slug);
            Assert.Equal(15, game.ReleaseDate.UtcDateTime.Hour);
            var duplicate = await client.PostAsJsonAsync("/api/v1/games", body with { title = "Acao no espaco" });
            Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

            var purchase = new { gameId = game.Id, amount = 0 };
            var responses = await Task.WhenAll(Enumerable.Range(0, 2)
                .Select(_ => client.PostAsJsonAsync("/api/v1/purchases", purchase)));
            Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
            Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict);
            Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(created.Headers.Location)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(created.Headers.Location)).StatusCode);
            Assert.Empty((await client.GetFromJsonAsync<GameResponse[]>("/api/v1/games"))!);
            var history = await client.GetFromJsonAsync<PurchaseResponse[]>("/api/v1/purchases/me");
            var saved = Assert.Single(history!);
            Assert.Equal(body.price, saved.OriginalPrice);
            Assert.Equal(body.price, saved.Amount);
            Assert.Equal(game.Id, saved.GameId);
        }
        finally
        {
            await factory.DisposeAsync();
            using var mongoClient = new MongoDB.Driver.MongoClient(mongo);
            await mongoClient.DropDatabaseAsync(database.DatabaseName);
            await using var admin = new Npgsql.NpgsqlConnection(Environment.GetEnvironmentVariable("FCG_TEST_POSTGRES"));
            await admin.OpenAsync();
            await using var drop = new Npgsql.NpgsqlCommand($"DROP DATABASE IF EXISTS \"fcg_{id}_test\" WITH (FORCE)", admin);
            await drop.ExecuteNonQueryAsync();
        }
    }
}
