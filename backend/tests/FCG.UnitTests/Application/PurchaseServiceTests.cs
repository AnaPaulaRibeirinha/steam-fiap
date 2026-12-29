using FCG.Application;
using FCG.Domain;
using FCG.Infrastructure;
using NSubstitute;

namespace FCG.UnitTests.Application;

public sealed class PurchaseServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();

    [Fact]
    public async Task CreateAsync_DeveUsarOPrecoAtualDoJogo()
    {
        var store = new InMemoryStore();
        var userId = Guid.NewGuid();
        _users.ExistsAsync(userId, Arg.Any<CancellationToken>()).Returns(true);
        var game = new Game { Title = "Game", Description = "Description", Price = 49.90m, Category = GameCategory.Action, ReleaseDate = DateTimeOffset.UtcNow };
        store.Games[game.Id] = game;

        var purchase = await new PurchaseService(store, _users).CreateAsync(new CreatePurchaseRequest { UserId = userId, GameId = game.Id }, CancellationToken.None);

        Assert.Equal(game.Price, purchase.Amount);
        Assert.Equal(userId, purchase.UserId);
        Assert.Equal(game.Id, purchase.GameId);
    }

    [Fact]
    public async Task CreateAsync_DeveLancarConflict_QuandoUsuarioJaPossuiOJogo()
    {
        var store = new InMemoryStore();
        var userId = Guid.NewGuid();
        _users.ExistsAsync(userId, Arg.Any<CancellationToken>()).Returns(true);
        var game = new Game { Title = "Game", Description = "Description", Price = 10m, Category = GameCategory.Action, ReleaseDate = DateTimeOffset.UtcNow };
        store.Games[game.Id] = game;
        var service = new PurchaseService(store, _users);
        var request = new CreatePurchaseRequest { UserId = userId, GameId = game.Id };
        await service.CreateAsync(request, CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_DeveLancarNotFound_QuandoUsuarioNaoExiste()
    {
        var service = new PurchaseService(new InMemoryStore(), _users);

        await Assert.ThrowsAsync<NotFoundException>(() => service.CreateAsync(new CreatePurchaseRequest { UserId = Guid.NewGuid(), GameId = Guid.NewGuid() }, CancellationToken.None));
    }
}
