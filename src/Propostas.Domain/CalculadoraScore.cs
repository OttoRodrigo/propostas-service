namespace Propostas.Domain;

public static class CalculadoraScore
{
    public static int Calcular(DadosScore dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        ArgumentOutOfRangeException.ThrowIfNegative(dados.RendaMensal);
        ArgumentOutOfRangeException.ThrowIfNegative(dados.TempoRelacionamentoMeses);
        ArgumentOutOfRangeException.ThrowIfNegative(dados.QuantidadeAtrasos);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dados.QuantidadeAtrasos, 4);

        var parcelaRenda = Math.Min(dados.RendaMensal / 20, 500);
        var parcelaTempo = Math.Min(dados.TempoRelacionamentoMeses, 100) * 3;
        var parcelaAtrasos = 200 - dados.QuantidadeAtrasos * 50;

        return parcelaRenda + parcelaTempo + parcelaAtrasos;
    }
}
