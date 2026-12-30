namespace FCG.Application;

public interface IGameService
{
    Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken ct);
    Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken ct);
    Task DeactivateAsync(Guid id, CancellationToken ct);
}
