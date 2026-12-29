namespace FCG.Domain;

public sealed class Game
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public GameCategory Category { get; set; }
    public DateTimeOffset ReleaseDate { get; set; }
}
