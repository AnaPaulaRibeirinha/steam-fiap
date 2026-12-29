using FCG.Domain;

namespace FCG.Application;

/// <summary>Emite o token de acesso (JWT) de um usuário autenticado.</summary>
public interface ITokenService
{
    AccessToken Generate(User user);
}
