namespace FCG.Domain;

public interface IPurchaseRepository
{
    Task<bool> TryInsertAsync(Purchase purchase, CancellationToken ct);
    Task<IReadOnlyList<Purchase>> GetByUserAsync(Guid userId, CancellationToken ct);
}
