using System.Collections.Concurrent;
using FCG.Domain;

namespace FCG.Infrastructure;

/// <summary>
// armazenamento temporário de Jogos e Compras até essas tasks migrarem para o EF Core.
// usuários já são persistidos no banco (ApplicationDbContext).
/// </summary>
public sealed class InMemoryStore
{
    public ConcurrentDictionary<Guid, Game> Games { get; } = new();
    public ConcurrentDictionary<Guid, Purchase> Purchases { get; } = new();
}
