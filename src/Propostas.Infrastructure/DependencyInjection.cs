using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Propostas.Application.Abstracoes;
using Propostas.Application.Propostas;
using Propostas.Infrastructure.Mensageria;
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
        services.AddScoped<IGerarPropostaHandler, GerarPropostaHandler>();
        services.AddScoped<IObterPropostaPorClienteHandler, ObterPropostaPorClienteHandler>();
        return services;
    }

    public static IServiceCollection AddProvedorDadosScore(this IServiceCollection services)
    {
        services.AddSingleton<IProvedorDadosScore, ProvedorDadosScoreSimulado>();
        return services;
    }

    public static IServiceCollection AddMensageria(this IServiceCollection services, IConfiguration configuration)
    {
        var host = configuration["RabbitMq:Host"] ?? "localhost";
        var usuario = configuration["RabbitMq:Username"]
            ?? throw new InvalidOperationException("RabbitMq:Username nao configurado.");
        var senha = configuration["RabbitMq:Password"]
            ?? throw new InvalidOperationException("RabbitMq:Password nao configurado.");

        services.AddScoped<IPublicadorEventos, PublicadorEventos>();
        services.AddMassTransit(x =>
        {
            x.AddEntityFrameworkOutbox<PropostasDbContext>(o =>
            {
                o.UsePostgres();
                o.QueryDelay = TimeSpan.FromSeconds(1);
            });
            x.AddConsumer<ClienteCadastradoConsumer>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(host, "/", h =>
                {
                    h.Username(usuario);
                    h.Password(senha);
                });
                cfg.ReceiveEndpoint("propostas-cliente-cadastrado", e =>
                {
                    e.UseMessageRetry(r => r.Intervals(
                        TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4)));
                    e.UseEntityFrameworkOutbox<PropostasDbContext>(context);
                    e.ConfigureConsumer<ClienteCadastradoConsumer>(context);
                });
            });
        });
        return services;
    }
}
