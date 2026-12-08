using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Propostas.Application.Abstracoes;
using Propostas.Infrastructure.Persistence;
using Propostas.Infrastructure.Score;

namespace Propostas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistencia(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<PropostasDbContext>(o => o.UseNpgsql(connectionString));
        services.AddScoped<IPropostaRepository, PropostaRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    public static IServiceCollection AddProvedorDadosScore(this IServiceCollection services)
    {
        services.AddSingleton<IProvedorDadosScore, ProvedorDadosScoreSimulado>();
        return services;
    }
}
