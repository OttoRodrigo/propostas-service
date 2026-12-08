namespace Propostas.Application.Propostas;
public record PropostaDto(Guid ClienteId, int Score, string Status, decimal LimitePorCartao, int QuantidadeCartoes);
