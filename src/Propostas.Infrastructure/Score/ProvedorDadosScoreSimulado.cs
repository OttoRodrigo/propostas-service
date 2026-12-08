using Propostas.Application.Abstracoes;
using Propostas.Domain;

namespace Propostas.Infrastructure.Score;

public sealed class ProvedorDadosScoreSimulado : IProvedorDadosScore
{
    public Task<DadosScore> ObterAsync(string cpf, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (cpf is null || cpf.Length != 11 || !cpf.All(char.IsAsciiDigit))
            throw new ArgumentException("O CPF deve conter exatamente 11 dígitos numéricos.", nameof(cpf));

        var d = cpf.Select(c => c - '0').ToArray();

        var renda = 1000 + d.Sum() * 100;
        var tempo = d[9] * 12 + d[10];
        var atrasos = d[0] % 5;

        return Task.FromResult(new DadosScore(renda, tempo, atrasos));
    }
}
