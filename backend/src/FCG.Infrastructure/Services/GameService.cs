using FCG.Application;
using FCG.Domain;

namespace FCG.Infrastructure;

public sealed class GameService(InMemoryStore store) : IGameService
{
    public Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<GameResponse>>(store.Games.Values.Select(ToResponse).OrderBy(g => g.Title).ToList());
    public Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(store.Games.TryGetValue(id, out var game) ? ToResponse(game) : null);
    public Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken cancellationToken)
    { var game = new Game { Title = request.Title.Trim(), Description = request.Description.Trim(), Price = request.Price, Category = request.Category, ReleaseDate = request.ReleaseDate }; store.Games[game.Id] = game; return Task.FromResult(ToResponse(game)); }
    private static GameResponse ToResponse(Game game) => new(game.Id, game.Title, game.Description, game.Price, game.Category, game.ReleaseDate);
}
