using Microsoft.Extensions.DependencyInjection;
using Propostas.Application.Abstracoes;
using Propostas.Domain;
using Propostas.Infrastructure;
using Propostas.Infrastructure.Score;

namespace Propostas.Tests;

public class ProvedorDadosScoreSimuladoTests
{
    private readonly ProvedorDadosScoreSimulado _provedor = new();

    [Fact]
    public async Task ObterAsync_CpfValido_DerivaDadosDosDigitos()
    {
        // Arrange
        const string cpf = "52998224725";

        // Act
        var dados = await _provedor.ObterAsync(cpf, CancellationToken.None);

        // Assert
        Assert.Equal(new DadosScore(6500, 29, 0), dados);
    }

    [Fact]
    public async Task ObterAsync_CpfValido_GeraScore612ComFaixaAprovadaDeDoisCartoes()
    {
        // Arrange
        const string cpf = "52998224725";

        // Act
        var dados = await _provedor.ObterAsync(cpf, CancellationToken.None);
        var score = CalculadoraScore.Calcular(dados);
        var faixa = FaixaScore.Para(score);

        // Assert
        Assert.Equal(612, score);
        Assert.Equal(StatusProposta.Aprovado, faixa.Status);
        Assert.Equal(5000m, faixa.LimitePorCartao);
        Assert.Equal(2, faixa.QuantidadeCartoes);
    }

    [Theory]
    [InlineData("40000000000", 70)]
    [InlineData("59999999999", 1000)]
    public async Task ObterAsync_CpfDeExtremo_GeraScoreEsperado(string cpf, int scoreEsperado)
    {
        // Arrange & Act
        var dados = await _provedor.ObterAsync(cpf, CancellationToken.None);
        var score = CalculadoraScore.Calcular(dados);

        // Assert
        Assert.Equal(scoreEsperado, score);
    }

    [Fact]
    public async Task ObterAsync_ChamadasRepetidas_RetornaSempreOsMesmosDados()
    {
        // Arrange
        const string cpf = "52998224725";

        // Act
        var primeiro = await _provedor.ObterAsync(cpf, CancellationToken.None);
        var segundo = await _provedor.ObterAsync(cpf, CancellationToken.None);
        var terceiro = await new ProvedorDadosScoreSimulado().ObterAsync(cpf, CancellationToken.None);

        // Assert
        Assert.Equal(primeiro, segundo);
        Assert.Equal(primeiro, terceiro);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567890")]
    [InlineData("123456789012")]
    [InlineData("1234567890a")]
    public async Task ObterAsync_CpfSemOnzeDigitos_LancaArgumentException(string cpf)
    {
        // Arrange & Act
        var acao = () => _provedor.ObterAsync(cpf, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(acao);
    }

    [Fact]
    public void AddProvedorDadosScore_Registro_ResolveSingletonDoProvedorSimulado()
    {
        // Arrange
        var services = new ServiceCollection().AddProvedorDadosScore();
        using var provider = services.BuildServiceProvider();

        // Act
        var primeiro = provider.GetRequiredService<IProvedorDadosScore>();
        var segundo = provider.GetRequiredService<IProvedorDadosScore>();

        // Assert
        Assert.IsType<ProvedorDadosScoreSimulado>(primeiro);
        Assert.Same(primeiro, segundo);
    }
}
