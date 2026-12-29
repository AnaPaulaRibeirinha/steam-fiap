using FCG.Domain;

namespace FCG.UnitTests;

/// <summary>Cria usuários válidos para os testes.</summary>
public static class UserBuilder
{
    public static User Create(string email = "player@fiap.com.br", UserRole role = UserRole.User, string passwordHash = "hash") =>
        User.Create(Name.Create("Player One"), Email.Create(email), passwordHash, role);
}
