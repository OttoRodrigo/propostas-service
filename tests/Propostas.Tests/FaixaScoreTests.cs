using Propostas.Domain;

namespace Propostas.Tests;

public class FaixaScoreTests
{
    [Theory]
    [InlineData(0, StatusProposta.Negado, 0, 0)]
    [InlineData(100, StatusProposta.Negado, 0, 0)]
    [InlineData(101, StatusProposta.Aprovado, 1000, 1)]
    [InlineData(500, StatusProposta.Aprovado, 1000, 1)]
    [InlineData(501, StatusProposta.Aprovado, 5000, 2)]
    [InlineData(1000, StatusProposta.Aprovado, 5000, 2)]
    public void Para_ScoreNoLimiteDaFaixa_RetornaStatusLimiteEQuantidade(
        int score, StatusProposta status, decimal limite, int quantidade)
    {
        // Arrange
        var esperado = new FaixaScore(status, limite, quantidade);

        // Act
        var faixa = FaixaScore.Para(score);

        // Assert
        Assert.Equal(esperado, faixa);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1001)]
    public void Para_ScoreForaDoIntervalo_LancaArgumentOutOfRangeException(int score)
    {
        // Arrange
        // Act
        Action acao = () => FaixaScore.Para(score);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(acao);
    }
}
