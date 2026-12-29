using FCG.Application;
using FCG.Domain;

namespace FCG.Infrastructure;

public sealed class PurchaseService(InMemoryStore store, IUserRepository userRepository) : IPurchaseService
{
    public async Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken)
    {
        if (!await userRepository.ExistsAsync(request.UserId, cancellationToken))
            throw new NotFoundException("Usuário não encontrado.");

        if (!store.Games.TryGetValue(request.GameId, out var game))
            throw new NotFoundException("Jogo não encontrado.");

        if (store.Purchases.Values.Any(p => p.UserId == request.UserId && p.GameId == request.GameId))
            throw new ConflictException("O usuário já possui este jogo.");

        var purchase = new Purchase { UserId = request.UserId, GameId = request.GameId, Amount = game.Price };
        store.Purchases[purchase.Id] = purchase;

        return ToResponse(purchase);
    }

    public Task<IReadOnlyList<PurchaseResponse>> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        IReadOnlyList<PurchaseResponse> purchases = store.Purchases.Values
            .Where(p => p.UserId == userId)
            .Select(ToResponse)
            .ToList();

        return Task.FromResult(purchases);
    }

    private static PurchaseResponse ToResponse(Purchase purchase) =>
        new(purchase.Id, purchase.UserId, purchase.GameId, purchase.Amount, purchase.PurchasedAt);
}
