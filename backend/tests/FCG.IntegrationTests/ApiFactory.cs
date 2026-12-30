using FCG.Domain;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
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
        builder.UseSetting("ConnectionStrings:MongoDb", "mongodb://localhost/fcg_test");
        builder.UseSetting("Database:EnsureCatalogIndexes", "false");
        builder.ConfigureTestServices(services =>
        {
            var games = Substitute.For<IGameRepository>();
            var purchases = Substitute.For<IPurchaseRepository>();
            var catalog = new Dictionary<Guid, Game>();
            var history = new Dictionary<(Guid, Guid), Purchase>();
            games.AddAsync(Arg.Any<Game>(), Arg.Any<CancellationToken>()).Returns(call =>
            {
                var game = call.Arg<Game>();
                catalog.Add(game.Id, game);
                return Task.CompletedTask;
            });
            games.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .Returns(call => catalog.GetValueOrDefault(call.Arg<Guid>()));
            purchases.TryInsertAsync(Arg.Any<Purchase>(), Arg.Any<CancellationToken>()).Returns(call =>
            {
                var purchase = call.Arg<Purchase>();
                return history.TryAdd((purchase.UserId, purchase.GameId), purchase);
            });
            purchases.GetByUserAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .Returns(call => history.Values.Where(p => p.UserId == call.Arg<Guid>()).ToArray());
            services.AddSingleton(games);
            services.AddSingleton(purchases);
        });
    }
}
