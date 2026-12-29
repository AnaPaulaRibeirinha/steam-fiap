namespace FCG.Application;

/// <summary>Gera e verifica hashes de senha. A implementação fica na Infraestrutura.</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}
