namespace FCG.Domain;

public enum GameCategory { Action, Adventure, Strategy, Sports, Simulation, RolePlaying }

public sealed class Game
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public GameCategory Category { get; set; }
    public DateTimeOffset ReleaseDate { get; set; }
}

public sealed class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Email { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed class Purchase
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public Guid GameId { get; init; }
    public decimal Amount { get; init; }
    public DateTimeOffset PurchasedAt { get; init; } = DateTimeOffset.UtcNow;
}
