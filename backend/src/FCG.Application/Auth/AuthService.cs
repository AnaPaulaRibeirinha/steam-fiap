using FCG.Domain;
using Microsoft.Extensions.Logging;

namespace FCG.Application;

/// <summary>
/// Valida as credenciais do usuário e emite o token JWT.
/// A mensagem de erro é sempre a mesma para não revelar se o e-mail existe.
/// </summary>
public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        Email email;
        try
        {
            email = Email.Create(request.Email);
        }
        catch (DomainException)
        {
            throw new AuthenticationFailedException();
        }

        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || !passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            logger.LogWarning("Login recusado: credenciais inválidas");
            throw new AuthenticationFailedException();
        }

        if (!user.IsActive)
        {
            logger.LogWarning("Login recusado: usuário {UserId} está desativado", user.Id);
            throw new AuthenticationFailedException("Usuário desativado.");
        }

        var token = tokenService.Generate(user);

        logger.LogInformation("Login realizado pelo usuário {UserId}", user.Id);

        return new LoginResponse(token.Token, "Bearer", token.ExpiresAt, UserResponse.FromEntity(user));
    }
}
