using FCG.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FCG.Infrastructure;

public sealed class PurchaseRepository(ApplicationDbContext db) : IPurchaseRepository
{
    public async Task<bool> TryInsertAsync(Purchase purchase, CancellationToken ct)
    {
        db.Purchases.Add(purchase);
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
               { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: PurchaseConfiguration.UniqueOwnership })
        {
            db.Entry(purchase).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<IReadOnlyList<Purchase>> GetByUserAsync(Guid userId, CancellationToken ct) =>
        await db.Purchases.AsNoTracking().Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PurchasedAt).ThenBy(p => p.Id).ToListAsync(ct);
}
