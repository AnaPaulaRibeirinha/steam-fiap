using FCG.Domain;

namespace FCG.Application;

public sealed class PurchaseService(IGameRepository games, IPurchaseRepository purchases, IUserRepository users)
    : IPurchaseService
{
    public async Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken ct)
    {
        if (!await users.ExistsAsync(request.UserId, ct))
            throw new NotFoundException("Usuário não encontrado.");

        var game = await games.GetByIdAsync(request.GameId, ct)
            ?? throw new NotFoundException("Jogo não encontrado.");
        if (!game.IsActive)
            throw new ConflictException("Jogo indisponível.");

        var purchase = new Purchase
        {
            UserId = request.UserId,
            GameId = game.Id,
            OriginalPrice = game.Price,
            Amount = game.Price
        };
        if (!await purchases.TryInsertAsync(purchase, ct))
            throw new ConflictException("O usuário já possui este jogo.");

        return ToResponse(purchase);
    }

    public async Task<IReadOnlyList<PurchaseResponse>> GetByUserAsync(Guid userId, CancellationToken ct) =>
        (await purchases.GetByUserAsync(userId, ct)).Select(ToResponse).ToList();

    private static PurchaseResponse ToResponse(Purchase purchase) =>
        new(purchase.Id, purchase.UserId, purchase.GameId, purchase.Amount, purchase.PurchasedAt,
            purchase.OriginalPrice, purchase.DiscountAmount);
}
