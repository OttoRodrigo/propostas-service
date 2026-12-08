using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Propostas.Api.Endpoints;
using Propostas.Application.Propostas;

namespace Propostas.Tests;

public class PropostasEndpointsTests
{
    private sealed class HandlerFake(PropostaDto? dto) : IObterPropostaPorClienteHandler
    {
        public Task<PropostaDto?> HandleAsync(Guid clienteId, CancellationToken ct) =>
            Task.FromResult(dto is not null && dto.ClienteId == clienteId ? dto : null);
    }

    private static async Task<(WebApplication App, HttpClient Client)> CriarAsync(PropostaDto? dto)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddScoped<IObterPropostaPorClienteHandler>(_ => new HandlerFake(dto));
        var app = builder.Build();
        app.MapPropostas();
        await app.StartAsync();
        return (app, app.GetTestClient());
    }

    [Fact]
    public async Task Get_PropostaExistente_Retorna200ComDados()
    {
        var clienteId = Guid.NewGuid();
        var esperado = new PropostaDto(clienteId, 612, "Aprovado", 5000m, 2);
        var (app, client) = await CriarAsync(esperado);
        await using var _ = app;

        var resposta = await client.GetAsync($"/api/v1/propostas/{clienteId}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(esperado, await resposta.Content.ReadFromJsonAsync<PropostaDto>());
    }

    [Fact]
    public async Task Get_PropostaInexistente_Retorna404()
    {
        var (app, client) = await CriarAsync(null);
        await using var _ = app;

        var resposta = await client.GetAsync($"/api/v1/propostas/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
