using Credito.Contratos;
using MassTransit;
using Microsoft.Extensions.Logging;
using Propostas.Application.Propostas;
namespace Propostas.Infrastructure.Mensageria;
public sealed class ClienteCadastradoConsumer(
    IGerarPropostaHandler handler,
    ILogger<ClienteCadastradoConsumer> logger) : IConsumer<ClienteCadastrado>
{
    public async Task Consume(ConsumeContext<ClienteCadastrado> context)
    {
        var evento = context.Message;
        logger.LogInformation("Processando ClienteCadastrado do cliente {ClienteId} (CPF {Cpf})",
            evento.ClienteId, MascararCpf(evento.Cpf));
        await handler.HandleAsync(new GerarPropostaComando(evento.ClienteId, evento.Cpf), context.CancellationToken);
    }
    internal static string MascararCpf(string? cpf) =>
        string.IsNullOrEmpty(cpf) || cpf.Length < 5 ? "***" : $"***{cpf[3..^2]}**";
}
