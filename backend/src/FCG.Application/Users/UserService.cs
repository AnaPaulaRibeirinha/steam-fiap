using FCG.Domain;
using Microsoft.Extensions.Logging;

namespace FCG.Application;

/// <summary>
/// Orquestra os casos de uso de Usuários. As regras de negócio ficam no agregado <see cref="User"/>
/// e nos Value Objects; aqui só coordenamos repositório, hash de senha e persistência.
/// </summary>
public sealed class UserService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ILogger<UserService> logger) : IUserService
{
    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var name = Name.Create(request.Name);
        var email = Email.Create(request.Email);
        var password = Password.Create(request.Password);

        if (await userRepository.EmailExistsAsync(email, cancellationToken))
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        var user = User.Create(name, email, passwordHasher.Hash(password.Value));

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Usuário {UserId} cadastrado com o perfil {Role}", user.Id, user.Role);

        return UserResponse.FromEntity(user);
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users.Select(UserResponse.FromEntity).ToList();
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await GetUserOrThrowAsync(id, cancellationToken);
        return UserResponse.FromEntity(user);
    }

    public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await GetUserOrThrowAsync(id, cancellationToken);
        var email = Email.Create(request.Email);

        if (email != user.Email && await userRepository.EmailExistsAsync(email, cancellationToken))
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        user.UpdateProfile(Name.Create(request.Name), email);
        await SaveAsync(user, cancellationToken);

        logger.LogInformation("Usuário {UserId} atualizado", user.Id);

        return UserResponse.FromEntity(user);
    }

    public async Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await GetUserOrThrowAsync(id, cancellationToken);

        if (!passwordHasher.Verify(user.PasswordHash, request.CurrentPassword))
            throw new DomainException("A senha atual não confere.");

        var newPassword = Password.Create(request.NewPassword);
        user.ChangePassword(passwordHasher.Hash(newPassword.Value));
        await SaveAsync(user, cancellationToken);

        logger.LogInformation("Senha do usuário {UserId} alterada", user.Id);
    }

    public async Task<UserResponse> ChangeRoleAsync(Guid id, UserRole role, CancellationToken cancellationToken)
    {
        var user = await GetUserOrThrowAsync(id, cancellationToken);

        if (role != UserRole.Administrator)
            await EnsureIsNotLastActiveAdministratorAsync(user, cancellationToken);

        user.ChangeRole(role);
        await SaveAsync(user, cancellationToken);

        logger.LogInformation("Perfil do usuário {UserId} alterado para {Role}", user.Id, user.Role);

        return UserResponse.FromEntity(user);
    }

    public async Task<UserResponse> DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await GetUserOrThrowAsync(id, cancellationToken);

        await EnsureIsNotLastActiveAdministratorAsync(user, cancellationToken);

        user.Deactivate();
        await SaveAsync(user, cancellationToken);

        logger.LogInformation("Usuário {UserId} desativado", user.Id);

        return UserResponse.FromEntity(user);
    }

    public async Task<UserResponse> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await GetUserOrThrowAsync(id, cancellationToken);

        user.Activate();
        await SaveAsync(user, cancellationToken);

        logger.LogInformation("Usuário {UserId} reativado", user.Id);

        return UserResponse.FromEntity(user);
    }

    private async Task<User> GetUserOrThrowAsync(Guid id, CancellationToken cancellationToken) =>
        await userRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException("Usuário não encontrado.");

    // regra: a plataforma precisa de pelo menos um administrador ativo para continuar sendo administrada.
    private async Task EnsureIsNotLastActiveAdministratorAsync(User user, CancellationToken cancellationToken)
    {
        if (user.Role != UserRole.Administrator || !user.IsActive)
            return;

        if (await userRepository.CountActiveAdministratorsAsync(cancellationToken) <= 1)
            throw new DomainException("A plataforma deve ter pelo menos um administrador ativo.");
    }

    private async Task SaveAsync(User user, CancellationToken cancellationToken)
    {
        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
