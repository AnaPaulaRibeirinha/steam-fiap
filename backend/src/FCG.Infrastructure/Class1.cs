using System.Collections.Concurrent;
using FCG.Application;
using FCG.Domain;

namespace FCG.Infrastructure;

public sealed class InMemoryStore
{
    public ConcurrentDictionary<Guid, Game> Games { get; } = new();
    public ConcurrentDictionary<Guid, User> Users { get; } = new();
    public ConcurrentDictionary<Guid, Purchase> Purchases { get; } = new();
}

public sealed class GameService(InMemoryStore store) : IGameService
{
    public Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<GameResponse>>(store.Games.Values.Select(ToResponse).OrderBy(g => g.Title).ToList());
    public Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(store.Games.TryGetValue(id, out var game) ? ToResponse(game) : null);
    public Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken cancellationToken)
    { var game = new Game { Title = request.Title.Trim(), Description = request.Description.Trim(), Price = request.Price, Category = request.Category, ReleaseDate = request.ReleaseDate }; store.Games[game.Id] = game; return Task.FromResult(ToResponse(game)); }
    private static GameResponse ToResponse(Game game) => new(game.Id, game.Title, game.Description, game.Price, game.Category, game.ReleaseDate);
}

public sealed class UserService(InMemoryStore store) : IUserService
{
    public Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<UserResponse>>(store.Users.Values.Select(ToResponse).OrderBy(u => u.Name).ToList());
    public Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    { if (store.Users.Values.Any(u => u.Email.Equals(request.Email.Trim(), StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("A user with this email already exists."); var user = new User { Name = request.Name.Trim(), Email = request.Email.Trim() }; store.Users[user.Id] = user; return Task.FromResult(ToResponse(user)); }
    private static UserResponse ToResponse(User user) => new(user.Id, user.Name, user.Email, user.CreatedAt);
}

public sealed class PurchaseService(InMemoryStore store) : IPurchaseService
{
    public Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken)
    { if (!store.Users.ContainsKey(request.UserId)) throw new KeyNotFoundException("User not found."); if (!store.Games.TryGetValue(request.GameId, out var game)) throw new KeyNotFoundException("Game not found."); if (store.Purchases.Values.Any(p => p.UserId == request.UserId && p.GameId == request.GameId)) throw new InvalidOperationException("The user already owns this game."); var purchase = new Purchase { UserId = request.UserId, GameId = request.GameId, Amount = game.Price }; store.Purchases[purchase.Id] = purchase; return Task.FromResult(new PurchaseResponse(purchase.Id, purchase.UserId, purchase.GameId, purchase.Amount, purchase.PurchasedAt)); }
    public Task<IReadOnlyList<PurchaseResponse>> GetByUserAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<PurchaseResponse>>(store.Purchases.Values.Where(p => p.UserId == userId).Select(p => new PurchaseResponse(p.Id, p.UserId, p.GameId, p.Amount, p.PurchasedAt)).ToList());
}
