using MassTransit;
using Microsoft.EntityFrameworkCore;
using Propostas.Domain;
namespace Propostas.Infrastructure.Persistence;
public class PropostasDbContext : DbContext
{
    public PropostasDbContext(DbContextOptions<PropostasDbContext> options) : base(options) { }
    public DbSet<Proposta> Propostas => Set<Proposta>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PropostasDbContext).Assembly);
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
