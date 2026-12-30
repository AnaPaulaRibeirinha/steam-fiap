namespace FCG.Domain;

public interface IGameRepository
{
    Task<Game?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Game>> ListActiveAsync(CancellationToken ct);
    Task AddAsync(Game game, CancellationToken ct);
    Task<bool> DeactivateAsync(Guid id, CancellationToken ct);
}
