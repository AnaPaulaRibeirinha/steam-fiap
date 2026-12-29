namespace FCG.Application;

/// <summary>Caso de uso de autenticação.</summary>
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
