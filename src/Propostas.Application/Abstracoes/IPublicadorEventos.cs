using Propostas.Domain;
namespace Propostas.Application.Abstracoes;
public interface IPublicadorEventos
{
    Task PublicarPropostaGeradaAsync(Proposta proposta, CancellationToken ct);
}
