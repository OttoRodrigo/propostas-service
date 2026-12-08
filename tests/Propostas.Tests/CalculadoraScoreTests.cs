using Propostas.Domain;

namespace Propostas.Tests;

public class CalculadoraScoreTests
{
    [Theory]
    [InlineData(1000, 0, 0, 250)]
    [InlineData(5000, 12, 2, 386)]
    [InlineData(3000, 50, 1, 450)]
    [InlineData(10000, 100, 0, 1000)]
    [InlineData(0, 0, 4, 0)]
    public void Calcular_DadosValidos_RetornaScoreEsperado(int renda, int tempo, int atrasos, int esperado)
    {
        // Arrange
        var dados = new DadosScore(renda, tempo, atrasos);

        // Act
        var score = CalculadoraScore.Calcular(dados);

        // Assert
        Assert.Equal(esperado, score);
    }

    [Fact]
    public void Calcular_ValoresMuitoAltos_LimitaParcelasSemOverflow()
    {
        // Arrange
        var dados = new DadosScore(int.MaxValue, int.MaxValue, 0);

        // Act
        var score = CalculadoraScore.Calcular(dados);

        // Assert
        Assert.Equal(1000, score);
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, -1)]
    [InlineData(0, 0, 5)]
    public void Calcular_EntradaInvalida_LancaArgumentOutOfRangeException(int renda, int tempo, int atrasos)
    {
        // Arrange
        var dados = new DadosScore(renda, tempo, atrasos);

        // Act
        Action acao = () => CalculadoraScore.Calcular(dados);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(acao);
    }

    [Fact]
    public void Calcular_MesmaEntradaVariasVezes_RetornaSempreOMesmoResultado()
    {
        // Arrange
        var dados = new DadosScore(5000, 12, 2);

        // Act
        var primeiro = CalculadoraScore.Calcular(dados);
        var segundo = CalculadoraScore.Calcular(dados);
        var terceiro = CalculadoraScore.Calcular(dados);

        // Assert
        Assert.Equal(primeiro, segundo);
        Assert.Equal(primeiro, terceiro);
    }
}
