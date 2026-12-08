using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Propostas.Domain;

namespace Propostas.Infrastructure.Persistence.Configurations;

public sealed class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("Propostas", t =>
        {
            t.HasCheckConstraint("CK_Propostas_Score", "\"Score\" >= 0 AND \"Score\" <= 1000");
            t.HasCheckConstraint("CK_Propostas_QuantidadeCartoes", "\"QuantidadeCartoes\" >= 0 AND \"QuantidadeCartoes\" <= 2");
        });

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.ClienteId).IsRequired();
        builder.HasIndex(p => p.ClienteId).IsUnique();

        builder.Property(p => p.Score).IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(p => p.LimitePorCartao)
            .HasColumnType("numeric(12,2)")
            .IsRequired();

        builder.Property(p => p.QuantidadeCartoes).IsRequired();

        builder.Property(p => p.CriadaEm)
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }
}
