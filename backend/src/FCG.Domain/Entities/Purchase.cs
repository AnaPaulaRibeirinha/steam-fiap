namespace FCG.Domain;

public sealed class Purchase
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public Guid GameId { get; init; }
    public decimal OriginalPrice { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal Amount { get; init; }
    public DateTimeOffset PurchasedAt { get; init; } = DateTimeOffset.UtcNow;
}
