using Propostas.Domain;

namespace Propostas.Application.Abstracoes;

public interface IProvedorDadosScore
{
    Task<DadosScore> ObterAsync(string cpf, CancellationToken ct);
}
