using FCG.Domain;

namespace FCG.Application;

public sealed class GameService(IGameRepository games) : IGameService
{
    public async Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken ct) =>
        (await games.ListActiveAsync(ct)).Select(ToResponse).ToList();

    public async Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var game = await games.GetByIdAsync(id, ct);
        return game is { IsActive: true } ? ToResponse(game) : null;
    }

    public async Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken ct)
    {
        var game = Game.Create(request.Title, request.Description, request.Price, request.Category, request.ReleaseDate);
        await games.AddAsync(game, ct);
        return ToResponse(game);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct)
    {
        if (!await games.DeactivateAsync(id, ct))
            throw new NotFoundException("Jogo não encontrado.");
    }

    private static GameResponse ToResponse(Game game) =>
        new(game.Id, game.Title, game.Description, game.Price, game.Category, game.ReleaseDate, game.Slug);
}
