using Microsoft.EntityFrameworkCore;
using Propostas.Infrastructure;
using Propostas.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("ConnectionStrings:Postgres nao configurada.");
builder.Services.AddPersistencia(connectionString);
builder.Services.AddProvedorDadosScore();
builder.Services.AddMensageria(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PropostasDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();
