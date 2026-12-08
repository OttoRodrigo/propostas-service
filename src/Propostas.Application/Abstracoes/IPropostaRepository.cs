using Propostas.Domain;

namespace Propostas.Application.Abstracoes;

public interface IPropostaRepository
{
    Task<bool> ExistePorClienteAsync(Guid clienteId, CancellationToken ct);
    Task AdicionarAsync(Proposta proposta, CancellationToken ct);
    Task<Proposta?> ObterPorClienteAsync(Guid clienteId, CancellationToken ct);
}
