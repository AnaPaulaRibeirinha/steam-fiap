namespace FCG.Application;

/// <summary>
/// Garante que as alterações de uma operação de negócio sejam gravadas juntas (tudo ou nada).
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
