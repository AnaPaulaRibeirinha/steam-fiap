using FCG.Application;
using FCG.Domain;
using NSubstitute;

namespace FCG.UnitTests.Application;

public sealed class PurchaseServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IGameRepository _games = Substitute.For<IGameRepository>();
    private readonly IPurchaseRepository _purchases = Substitute.For<IPurchaseRepository>();
    private readonly CreatePurchaseRequest _request = new() { UserId = Guid.NewGuid(), GameId = Guid.NewGuid() };
    private readonly PurchaseService _service;

    public PurchaseServiceTests()
    {
        _service = new PurchaseService(_games, _purchases, _users);
        _users.ExistsAsync(_request.UserId, default).Returns(true);
        SetupGame(true, 49.90m);
    }

    private void SetupGame(bool active, decimal price) =>
        _games.GetByIdAsync(_request.GameId, default).Returns(new Game
        {
            Id = _request.GameId, Title = "Jogo", Slug = "jogo", Description = "Teste",
            IsActive = active, Price = price
        });

    [Theory]
    [InlineData(49.90)]
    [InlineData(0)]
    public async Task CreateAsync_DeveUsarOPrecoAtualDoJogo(decimal price)
    {
        SetupGame(true, price);
        _purchases.TryInsertAsync(Arg.Any<Purchase>(), default).Returns(true);
        var purchase = await _service.CreateAsync(_request, default);

        Assert.Equal(price, purchase.OriginalPrice);
        Assert.Equal(price, purchase.Amount);
        Assert.Equal(_request.UserId, purchase.UserId);
        Assert.Equal(_request.GameId, purchase.GameId);
    }

    [Fact]
    public async Task CreateAsync_DeveLancarConflict_QuandoUsuarioJaPossuiOJogo()
    {
        _purchases.TryInsertAsync(Arg.Any<Purchase>(), default).Returns(false);
        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(_request, default));
    }

    [Fact]
    public async Task CreateAsync_DeveLancarNotFound_QuandoUsuarioNaoExiste()
    {
        _users.ExistsAsync(_request.UserId, default).Returns(false);
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(_request, default));
    }

    [Fact]
    public async Task CreateAsync_DeveRejeitarJogoIndisponivel()
    {
        SetupGame(false, 10);
        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(_request, default));
        await _purchases.DidNotReceive().TryInsertAsync(Arg.Any<Purchase>(), Arg.Any<CancellationToken>());
    }
}
