using Credito.Contratos;
using MassTransit;
using Propostas.Application.Abstracoes;
using Propostas.Domain;
namespace Propostas.Infrastructure.Mensageria;
public sealed class PublicadorEventos(IPublishEndpoint publishEndpoint) : IPublicadorEventos
{
    public Task PublicarPropostaGeradaAsync(Proposta proposta, CancellationToken ct) =>
        publishEndpoint.Publish(
            new PropostaGerada(
                proposta.ClienteId, proposta.Score, proposta.Status.ToString(),
                proposta.LimitePorCartao, proposta.QuantidadeCartoes),
            ct);
}
