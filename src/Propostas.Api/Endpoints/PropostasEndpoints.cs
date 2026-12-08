using Microsoft.AspNetCore.Mvc;
using Propostas.Application.Propostas;
namespace Propostas.Api.Endpoints;
public static class PropostasEndpoints
{
    public static IEndpointRouteBuilder MapPropostas(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/v1/propostas").WithTags("Propostas");
        grupo.MapGet("/{clienteId:guid}", ObterAsync)
            .WithName("ObterPropostaPorCliente")
            .WithSummary("Consulta a proposta de um cliente")
            .Produces<PropostaDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
        return app;
    }
    private static async Task<IResult> ObterAsync(
        Guid clienteId, IObterPropostaPorClienteHandler handler, CancellationToken ct)
    {
        var proposta = await handler.HandleAsync(clienteId, ct);
        return proposta is null
            ? Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Nao encontrado",
                detail: "Proposta nao encontrada.")
            : Results.Ok(proposta);
    }
}
