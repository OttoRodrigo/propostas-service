using Propostas.Application.Abstracoes;
using Propostas.Application.Propostas;
using Propostas.Domain;

namespace Propostas.Tests;

public class GerarPropostaHandlerTests
{
    private sealed class RepositorioFake : IPropostaRepository
    {
        public List<Proposta> Itens { get; } = new();
        public Task<bool> ExistePorClienteAsync(Guid clienteId, CancellationToken ct) =>
            Task.FromResult(Itens.Any(p => p.ClienteId == clienteId));
        public Task AdicionarAsync(Proposta proposta, CancellationToken ct)
        {
            Itens.Add(proposta);
            return Task.CompletedTask;
        }
        public Task<Proposta?> ObterPorClienteAsync(Guid clienteId, CancellationToken ct) =>
            Task.FromResult(Itens.FirstOrDefault(p => p.ClienteId == clienteId));
    }

    private sealed class ProvedorFake(Func<DadosScore> fabrica) : IProvedorDadosScore
    {
        public int Chamadas { get; private set; }
        public string? UltimoCpf { get; private set; }
        public Task<DadosScore> ObterAsync(string cpf, CancellationToken ct)
        {
            Chamadas++;
            UltimoCpf = cpf;
            return Task.FromResult(fabrica());
        }
    }

    private sealed class PublicadorFake : IPublicadorEventos
    {
        public List<Proposta> Publicadas { get; } = new();
        public Task PublicarPropostaGeradaAsync(Proposta proposta, CancellationToken ct)
        {
            Publicadas.Add(proposta);
            return Task.CompletedTask;
        }
    }

    private sealed class UnitOfWorkFake : IUnitOfWork
    {
        public int Commits { get; private set; }
        public Task CommitAsync(CancellationToken ct)
        {
            Commits++;
            return Task.CompletedTask;
        }
    }

    private static (GerarPropostaHandler Handler, RepositorioFake Repo, ProvedorFake Provedor, PublicadorFake Pub, UnitOfWorkFake Uow)
        Criar(Func<DadosScore> dados)
    {
        var repo = new RepositorioFake();
        var provedor = new ProvedorFake(dados);
        var pub = new PublicadorFake();
        var uow = new UnitOfWorkFake();
        return (new GerarPropostaHandler(repo, provedor, pub, uow), repo, provedor, pub, uow);
    }

    // CPF 52998224725 => renda 6500, tempo 29, atrasos 0 => score 612
    private static DadosScore Dados612() => new(6500, 29, 0);

    [Fact]
    public async Task HandleAsync_PropostaNova_GravaUmaPropostaEPublicaUmEventoCoerente()
    {
        var (handler, repo, provedor, pub, uow) = Criar(Dados612);
        var clienteId = Guid.NewGuid();

        await handler.HandleAsync(new GerarPropostaComando(clienteId, "52998224725"), CancellationToken.None);

        var proposta = Assert.Single(repo.Itens);
        Assert.Equal("52998224725", provedor.UltimoCpf);
        Assert.Equal(clienteId, proposta.ClienteId);
        Assert.Equal(612, proposta.Score);
        Assert.Equal(StatusProposta.Aprovado, proposta.Status);
        Assert.Equal(5000m, proposta.LimitePorCartao);
        Assert.Equal(2, proposta.QuantidadeCartoes);
        Assert.Same(proposta, Assert.Single(pub.Publicadas));
        Assert.Equal(1, uow.Commits);
    }

    [Fact]
    public async Task HandleAsync_ScoreNegado_GravaPropostaSemCartoes()
    {
        var (handler, repo, _, pub, _) = Criar(() => new DadosScore(0, 0, 4));

        await handler.HandleAsync(new GerarPropostaComando(Guid.NewGuid(), "40000000000"), CancellationToken.None);

        var proposta = Assert.Single(repo.Itens);
        Assert.Equal(0, proposta.Score);
        Assert.Equal(StatusProposta.Negado, proposta.Status);
        Assert.Equal(0, proposta.QuantidadeCartoes);
        Assert.Single(pub.Publicadas);
    }

    [Fact]
    public async Task HandleAsync_MensagemDuplicada_NaoAlteraNadaNemPublicaDeNovo()
    {
        var (handler, repo, provedor, pub, uow) = Criar(Dados612);
        var comando = new GerarPropostaComando(Guid.NewGuid(), "52998224725");

        await handler.HandleAsync(comando, CancellationToken.None);
        var primeira = repo.Itens.Single();
        await handler.HandleAsync(comando, CancellationToken.None);

        Assert.Same(primeira, Assert.Single(repo.Itens));
        Assert.Single(pub.Publicadas);
        Assert.Equal(1, provedor.Chamadas);
        Assert.Equal(1, uow.Commits);
    }

    [Fact]
    public async Task HandleAsync_ProvedorLancaExcecao_NaoGravaNemPublicaEPropagaExcecao()
    {
        var (handler, repo, _, pub, uow) = Criar(() => throw new InvalidOperationException("bureau indisponivel"));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new GerarPropostaComando(Guid.NewGuid(), "52998224725"), CancellationToken.None));

        Assert.Equal("bureau indisponivel", ex.Message);
        Assert.Empty(repo.Itens);
        Assert.Empty(pub.Publicadas);
        Assert.Equal(0, uow.Commits);
    }
}
