using FCG.Application;
using FCG.Domain;

namespace FCG.Infrastructure;

public sealed class PurchaseService(InMemoryStore store) : IPurchaseService
{
    public Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken)
    { if (!store.Users.ContainsKey(request.UserId)) throw new KeyNotFoundException("User not found."); if (!store.Games.TryGetValue(request.GameId, out var game)) throw new KeyNotFoundException("Game not found."); if (store.Purchases.Values.Any(p => p.UserId == request.UserId && p.GameId == request.GameId)) throw new InvalidOperationException("The user already owns this game."); var purchase = new Purchase { UserId = request.UserId, GameId = request.GameId, Amount = game.Price }; store.Purchases[purchase.Id] = purchase; return Task.FromResult(new PurchaseResponse(purchase.Id, purchase.UserId, purchase.GameId, purchase.Amount, purchase.PurchasedAt)); }
    public Task<IReadOnlyList<PurchaseResponse>> GetByUserAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<PurchaseResponse>>(store.Purchases.Values.Where(p => p.UserId == userId).Select(p => new PurchaseResponse(p.Id, p.UserId, p.GameId, p.Amount, p.PurchasedAt)).ToList());
}
