using Propostas.Application.Abstracoes;
namespace Propostas.Application.Propostas;
public sealed class ObterPropostaPorClienteHandler(IPropostaRepository repositorio) : IObterPropostaPorClienteHandler
{
    public async Task<PropostaDto?> HandleAsync(Guid clienteId, CancellationToken ct)
    {
        var p = await repositorio.ObterPorClienteAsync(clienteId, ct);
        return p is null
            ? null
            : new PropostaDto(p.ClienteId, p.Score, p.Status.ToString(), p.LimitePorCartao, p.QuantidadeCartoes);
    }
}
