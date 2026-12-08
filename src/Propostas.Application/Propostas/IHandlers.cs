namespace Propostas.Application.Propostas;
public interface IGerarPropostaHandler
{
    Task HandleAsync(GerarPropostaComando comando, CancellationToken ct);
}
public interface IObterPropostaPorClienteHandler
{
    Task<PropostaDto?> HandleAsync(Guid clienteId, CancellationToken ct);
}
