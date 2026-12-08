namespace Propostas.Domain;

public sealed record FaixaScore(StatusProposta Status, decimal LimitePorCartao, int QuantidadeCartoes)
{
    public static FaixaScore Para(int score)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(score);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(score, 1000);

        return score switch
        {
            <= 100 => new FaixaScore(StatusProposta.Negado, 0m, 0),
            <= 500 => new FaixaScore(StatusProposta.Aprovado, 1000m, 1),
            _ => new FaixaScore(StatusProposta.Aprovado, 5000m, 2)
        };
    }
}
