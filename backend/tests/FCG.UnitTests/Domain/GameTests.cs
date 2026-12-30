using FCG.Domain;

namespace FCG.UnitTests.Domain;

public class GameTests
{
    [Fact]
    public void Create_NormalizaSlug()
    {
        var game = Game.Create(" Ação: O Retorno! ", "Teste", 0, GameCategory.Action, default);
        Assert.Equal("acao-o-retorno", game.Slug);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1.005)]
    [InlineData(1000000)]
    public void Create_RejeitaPrecoInvalido(decimal price) =>
        Assert.Throws<DomainException>(() => Game.Create("Jogo", "Teste", price, GameCategory.Action, default));
}
