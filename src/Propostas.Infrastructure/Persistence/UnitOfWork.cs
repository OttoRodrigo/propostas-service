using Propostas.Application.Abstracoes;

namespace Propostas.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly PropostasDbContext _context;

    public UnitOfWork(PropostasDbContext context) => _context = context;

    public Task CommitAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}
