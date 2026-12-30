using FCG.Application;
using FCG.Domain;
using MongoDB.Driver;

namespace FCG.Infrastructure;

internal sealed class MongoGameRepository(IMongoCollection<GameDocument> games) : IGameRepository
{
    public async Task<Game?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var document = await games.Find(g => g.Id == id).FirstOrDefaultAsync(ct);
        return document?.ToDomain();
    }

    public async Task<IReadOnlyList<Game>> ListActiveAsync(CancellationToken ct)
    {
        var documents = await games.Find(g => g.IsActive).SortBy(g => g.Title).ThenBy(g => g.Id).ToListAsync(ct);
        return documents.Select(g => g.ToDomain()).ToList();
    }

    public async Task AddAsync(Game game, CancellationToken ct)
    {
        try
        {
            await games.InsertOneAsync(GameDocument.From(game), cancellationToken: ct);
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            throw new ConflictException("Já existe um jogo com esse identificador ou slug.");
        }
    }

    public async Task<bool> DeactivateAsync(Guid id, CancellationToken ct)
    {
        var result = await games.UpdateOneAsync(g => g.Id == id,
            Builders<GameDocument>.Update.Set(g => g.IsActive, false), cancellationToken: ct);
        return result.MatchedCount > 0;
    }
}
