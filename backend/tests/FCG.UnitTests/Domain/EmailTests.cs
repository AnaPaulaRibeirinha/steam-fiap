using FCG.Domain;

namespace FCG.UnitTests.Domain;

public sealed class EmailTests
{
    [Theory]
    [InlineData("player@fiap.com.br")]
    [InlineData("nome.sobrenome+tag@alura.com")]
    public void Create_DeveAceitar_QuandoFormatoValido(string value)
    {
        var email = Email.Create(value);

        Assert.Equal(value, email.Value);
    }

    [Fact]
    public void Create_DeveNormalizar_ParaMinusculasSemEspacos()
    {
        var email = Email.Create("  Player@FIAP.com.BR ");

        Assert.Equal("player@fiap.com.br", email.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("sem-arroba.com")]
    [InlineData("sem-dominio@")]
    [InlineData("@sem-usuario.com")]
    [InlineData("com espaco@fiap.com")]
    [InlineData("sem-ponto@fiap")]
    public void Create_DeveLancarDomainException_QuandoFormatoInvalido(string? value)
    {
        Assert.Throws<DomainException>(() => Email.Create(value));
    }

    [Fact]
    public void Emails_ComMesmoValor_DevemSerIguais()
    {
        Assert.Equal(Email.Create("a@fiap.com"), Email.Create("A@FIAP.com"));
    }
}
