namespace FCG.Application;

public interface IGameService { Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken cancellationToken); Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken); Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken cancellationToken); }
