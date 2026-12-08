using Propostas.Application.Abstracoes;
using Propostas.Domain;
namespace Propostas.Application.Propostas;
public sealed class GerarPropostaHandler(
    IPropostaRepository repositorio,
    IProvedorDadosScore provedor,
    IPublicadorEventos publicador,
    IUnitOfWork unitOfWork) : IGerarPropostaHandler
{
    public async Task HandleAsync(GerarPropostaComando comando, CancellationToken ct)
    {
        if (await repositorio.ExistePorClienteAsync(comando.ClienteId, ct))
            return;

        var dados = await provedor.ObterAsync(comando.Cpf, ct);
        var score = CalculadoraScore.Calcular(dados);
        var faixa = FaixaScore.Para(score);
        var proposta = new Proposta(
            Guid.NewGuid(), comando.ClienteId, score,
            faixa.Status, faixa.LimitePorCartao, faixa.QuantidadeCartoes, DateTime.UtcNow);

        await repositorio.AdicionarAsync(proposta, ct);
        await publicador.PublicarPropostaGeradaAsync(proposta, ct);
        await unitOfWork.CommitAsync(ct);
    }
}
