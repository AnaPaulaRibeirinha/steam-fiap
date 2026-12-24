using System.Collections.Concurrent;
using FCG.Domain;

namespace FCG.Infrastructure;

public sealed class InMemoryStore
{
    public ConcurrentDictionary<Guid, Game> Games { get; } = new();
    public ConcurrentDictionary<Guid, User> Users { get; } = new();
    public ConcurrentDictionary<Guid, Purchase> Purchases { get; } = new();
}
