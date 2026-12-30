using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace FCG.Infrastructure;

public static class CatalogIndexes
{
    public static async Task EnsureCatalogIndexesAsync(this IServiceProvider provider, CancellationToken ct = default)
    {
        var games = provider.GetRequiredService<IMongoCollection<GameDocument>>();
        var keys = Builders<GameDocument>.IndexKeys;
        await games.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<GameDocument>(keys.Ascending(g => g.Slug),
                new CreateIndexOptions { Name = "ux_slug", Unique = true }),
            new CreateIndexModel<GameDocument>(keys.Ascending(g => g.IsActive).Ascending(g => g.Title).Ascending(g => g.Id)),
            new CreateIndexModel<GameDocument>(keys.Ascending(g => g.Category))
        ], cancellationToken: ct);
    }
}
