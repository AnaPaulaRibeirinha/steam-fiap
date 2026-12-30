namespace FCG.Application;

/// <summary>Purchase returned by the API.</summary>
public sealed record PurchaseResponse(Guid Id, Guid UserId, Guid GameId, decimal Amount, DateTimeOffset PurchasedAt, decimal OriginalPrice, decimal DiscountAmount);
