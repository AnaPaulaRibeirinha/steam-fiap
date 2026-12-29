using FCG.Domain;

namespace FCG.UnitTests.Domain;

public sealed class NameTests
{
    [Fact]
    public void Create_DeveRemoverEspacosDasPontas()
    {
        Assert.Equal("Player One", Name.Create("  Player One ").Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_DeveLancarDomainException_QuandoVazio(string? value)
    {
        Assert.Throws<DomainException>(() => Name.Create(value));
    }

    [Fact]
    public void Create_DeveLancarDomainException_QuandoMaiorQueOLimite()
    {
        var value = new string('a', Name.MaxLength + 1);

        Assert.Throws<DomainException>(() => Name.Create(value));
    }
}
