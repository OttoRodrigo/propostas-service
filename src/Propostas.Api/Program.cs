using Microsoft.EntityFrameworkCore;
using Propostas.Api.Endpoints;
using Propostas.Api.Middleware;
using Propostas.Infrastructure;
using Propostas.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("ConnectionStrings:Postgres nao configurada.");
builder.Services.AddPersistencia(connectionString);
builder.Services.AddProvedorDadosScore();
builder.Services.AddMensageria(builder.Configuration);

var app = builder.Build();
app.UseMiddleware<TratamentoErrosMiddleware>();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PropostasDbContext>();
    await db.Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapPropostas();

app.Run();
