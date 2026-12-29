using FCG.Domain;

namespace FCG.Application;

/// <summary>Casos de uso do contexto de Usuários.</summary>
public interface IUserService
{
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken);
    Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken cancellationToken);
    Task<UserResponse> ChangeRoleAsync(Guid id, UserRole role, CancellationToken cancellationToken);
    Task<UserResponse> DeactivateAsync(Guid id, CancellationToken cancellationToken);
    Task<UserResponse> ActivateAsync(Guid id, CancellationToken cancellationToken);
}
