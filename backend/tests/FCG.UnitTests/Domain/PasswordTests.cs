using FCG.Domain;

namespace FCG.UnitTests.Domain;

/// <summary>
/// Regra do Tech Challenge: senha segura com no mínimo 8 caracteres, contendo letras, números e caracteres especiais.
/// Estes testes foram escritos antes da implementação do Value Object Password (TDD).
/// </summary>
public sealed class PasswordTests
{
    [Theory]
    [InlineData("Senha@123")]
    [InlineData("abc12345!")]
    [InlineData("P4ssw0rd#Forte")]
    public void Create_DeveAceitar_QuandoAtendeAPolitica(string value)
    {
        var password = Password.Create(value);

        Assert.Equal(value, password.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_DeveRejeitar_QuandoVazia(string? value)
    {
        var ex = Assert.Throws<DomainException>(() => Password.Create(value));
        Assert.Contains("obrigatória", ex.Message);
    }

    [Fact]
    public void Create_DeveRejeitar_QuandoTemMenosDe8Caracteres()
    {
        var ex = Assert.Throws<DomainException>(() => Password.Create("Ab@1234"));
        Assert.Contains("mínimo", ex.Message);
    }

    [Fact]
    public void Create_DeveRejeitar_QuandoNaoTemLetra()
    {
        var ex = Assert.Throws<DomainException>(() => Password.Create("12345678@"));
        Assert.Contains("letra", ex.Message);
    }

    [Fact]
    public void Create_DeveRejeitar_QuandoNaoTemNumero()
    {
        var ex = Assert.Throws<DomainException>(() => Password.Create("SenhaForte@"));
        Assert.Contains("número", ex.Message);
    }

    [Fact]
    public void Create_DeveRejeitar_QuandoNaoTemCaractereEspecial()
    {
        var ex = Assert.Throws<DomainException>(() => Password.Create("Senha1234"));
        Assert.Contains("especial", ex.Message);
    }

    [Fact]
    public void ToString_NaoDeveExporASenha()
    {
        Assert.DoesNotContain("Senha@123", Password.Create("Senha@123").ToString());
    }
}
