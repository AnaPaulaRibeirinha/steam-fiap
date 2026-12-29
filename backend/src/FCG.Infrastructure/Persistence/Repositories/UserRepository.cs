using FCG.Domain;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure;

public sealed class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<bool> EmailExistsAsync(Email email, CancellationToken cancellationToken) =>
        context.Users.AnyAsync(u => u.Email == email, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        context.Users.AnyAsync(u => u.Id == id, cancellationToken);

    public Task<bool> AnyAdministratorAsync(CancellationToken cancellationToken) =>
        context.Users.AnyAsync(u => u.Role == UserRole.Administrator, cancellationToken);

    public Task<int> CountActiveAdministratorsAsync(CancellationToken cancellationToken) =>
        context.Users.CountAsync(u => u.Role == UserRole.Administrator && u.IsActive, cancellationToken);

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync(cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken) =>
        await context.Users.AddAsync(user, cancellationToken);

    public void Update(User user) => context.Users.Update(user);
}
