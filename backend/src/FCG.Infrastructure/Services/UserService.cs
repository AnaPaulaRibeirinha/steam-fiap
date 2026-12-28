using FCG.Application;
using FCG.Domain;

namespace FCG.Infrastructure;

public sealed class UserService(InMemoryStore store) : IUserService
{
    public Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<UserResponse>>(store.Users.Values.Select(ToResponse).OrderBy(u => u.Name).ToList());
    public Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    { if (store.Users.Values.Any(u => u.Email.Equals(request.Email.Trim(), StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("A user with this email already exists."); var user = new User { Name = request.Name.Trim(), Email = request.Email.Trim() }; store.Users[user.Id] = user; return Task.FromResult(ToResponse(user)); }
    private static UserResponse ToResponse(User user) => new(user.Id, user.Name, user.Email, user.CreatedAt);
}
