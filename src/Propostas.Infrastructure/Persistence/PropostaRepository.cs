using Microsoft.EntityFrameworkCore;
using Propostas.Application.Abstracoes;
using Propostas.Domain;

namespace Propostas.Infrastructure.Persistence;

public sealed class PropostaRepository : IPropostaRepository
{
    private readonly PropostasDbContext _context;

    public PropostaRepository(PropostasDbContext context) => _context = context;

    public Task<bool> ExistePorClienteAsync(Guid clienteId, CancellationToken ct) =>
        _context.Propostas.AnyAsync(p => p.ClienteId == clienteId, ct);

    public async Task AdicionarAsync(Proposta proposta, CancellationToken ct) =>
        await _context.Propostas.AddAsync(proposta, ct);

    public Task<Proposta?> ObterPorClienteAsync(Guid clienteId, CancellationToken ct) =>
        _context.Propostas.AsNoTracking().FirstOrDefaultAsync(p => p.ClienteId == clienteId, ct);
}
