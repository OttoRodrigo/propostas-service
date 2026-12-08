using Propostas.Application.Abstracoes;
using Propostas.Application.Propostas;
using Propostas.Domain;

namespace Propostas.Tests;

public class ObterPropostaPorClienteHandlerTests
{
    private sealed class RepositorioFake(Proposta? proposta) : IPropostaRepository
    {
        public Task<bool> ExistePorClienteAsync(Guid clienteId, CancellationToken ct) => Task.FromResult(proposta is not null);
        public Task AdicionarAsync(Proposta p, CancellationToken ct) => Task.CompletedTask;
        public Task<Proposta?> ObterPorClienteAsync(Guid clienteId, CancellationToken ct) =>
            Task.FromResult(proposta is not null && proposta.ClienteId == clienteId ? proposta : null);
    }

    [Fact]
    public async Task HandleAsync_PropostaExistente_RetornaDto()
    {
        var clienteId = Guid.NewGuid();
        var proposta = new Proposta(Guid.NewGuid(), clienteId, 612, StatusProposta.Aprovado, 5000m, 2, DateTime.UtcNow);
        var handler = new ObterPropostaPorClienteHandler(new RepositorioFake(proposta));

        var dto = await handler.HandleAsync(clienteId, CancellationToken.None);

        Assert.Equal(new PropostaDto(clienteId, 612, "Aprovado", 5000m, 2), dto);
    }

    [Fact]
    public async Task HandleAsync_PropostaInexistente_RetornaNulo()
    {
        var handler = new ObterPropostaPorClienteHandler(new RepositorioFake(null));

        var dto = await handler.HandleAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(dto);
    }
}
