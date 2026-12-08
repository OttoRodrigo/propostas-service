namespace Propostas.Domain;

public sealed class Proposta
{
    private Proposta() { }

    public Proposta(
        Guid id,
        Guid clienteId,
        int score,
        StatusProposta status,
        decimal limitePorCartao,
        int quantidadeCartoes,
        DateTime criadaEm)
    {
        Id = id;
        ClienteId = clienteId;
        Score = score;
        Status = status;
        LimitePorCartao = limitePorCartao;
        QuantidadeCartoes = quantidadeCartoes;
        CriadaEm = criadaEm;
    }

    public Guid Id { get; private set; }
    public Guid ClienteId { get; private set; }
    public int Score { get; private set; }
    public StatusProposta Status { get; private set; }
    public decimal LimitePorCartao { get; private set; }
    public int QuantidadeCartoes { get; private set; }
    public DateTime CriadaEm { get; private set; }
}
