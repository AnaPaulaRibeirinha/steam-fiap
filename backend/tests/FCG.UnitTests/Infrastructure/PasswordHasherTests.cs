using FCG.Infrastructure;

namespace FCG.UnitTests.Infrastructure;

public sealed class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_NaoDeveGuardarASenhaEmTextoPuro()
    {
        var hash = _hasher.Hash("Senha@123");

        Assert.DoesNotContain("Senha@123", hash);
    }

    [Fact]
    public void Hash_DeveGerarHashesDiferentesParaAMesmaSenha()
    {
        Assert.NotEqual(_hasher.Hash("Senha@123"), _hasher.Hash("Senha@123"));
    }

    [Fact]
    public void Verify_DeveConferirSomenteASenhaCorreta()
    {
        var hash = _hasher.Hash("Senha@123");

        Assert.True(_hasher.Verify(hash, "Senha@123"));
        Assert.False(_hasher.Verify(hash, "Outra@123"));
    }
}
