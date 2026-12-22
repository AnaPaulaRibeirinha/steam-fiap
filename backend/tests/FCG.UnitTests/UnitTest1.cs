using FCG.Application;
using FCG.Domain;
using FCG.Infrastructure;

namespace FCG.UnitTests;

public sealed class PurchaseServiceTests
{
    [Fact]
    public async Task CreateAsync_UsesCurrentGamePrice()
    {
        var store = new InMemoryStore();
        var user = new User { Name = "Ada", Email = "ada@example.com" };
        var game = new Game { Title = "Game", Description = "Description", Price = 49.90m, Category = GameCategory.Action, ReleaseDate = DateTimeOffset.UtcNow };
        store.Users[user.Id] = user;
        store.Games[game.Id] = game;

        var purchase = await new PurchaseService(store).CreateAsync(new CreatePurchaseRequest { UserId = user.Id, GameId = game.Id }, CancellationToken.None);

        Assert.Equal(game.Price, purchase.Amount);
        Assert.Equal(user.Id, purchase.UserId);
        Assert.Equal(game.Id, purchase.GameId);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicatePurchase()
    {
        var store = new InMemoryStore();
        var user = new User { Name = "Ada", Email = "ada@example.com" };
        var game = new Game { Title = "Game", Description = "Description", Price = 10m, Category = GameCategory.Action, ReleaseDate = DateTimeOffset.UtcNow };
        store.Users[user.Id] = user;
        store.Games[game.Id] = game;
        var service = new PurchaseService(store);
        var request = new CreatePurchaseRequest { UserId = user.Id, GameId = game.Id };
        await service.CreateAsync(request, CancellationToken.None);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(request, CancellationToken.None));
    }
}
