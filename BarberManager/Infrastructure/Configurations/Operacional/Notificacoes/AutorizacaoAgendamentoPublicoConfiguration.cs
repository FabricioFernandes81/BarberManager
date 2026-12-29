
using Domain.Entities.Notificacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Operacional.Notificacoes;

public sealed class AutorizacaoAgendamentoPublicoConfiguration
    : IEntityTypeConfiguration<AutorizacaoAgendamentoPublico>
{
    public void Configure(
        EntityTypeBuilder<AutorizacaoAgendamentoPublico> builder)
    {
        builder.ToTable("AutorizacoesAgendamentoPublico");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmpresaId)
            .IsRequired();

        builder.Property(x => x.ClienteId)
            .IsRequired();

        builder.Property(x => x.ServicoId)
            .IsRequired();

        builder.Property(x => x.ProfissionalId)
            .IsRequired();

        builder.Property(x => x.DataHoraInicio)
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(x => x.TokenHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.ExpiraEmUtc)
            .IsRequired();

        builder.Property(x => x.ConsumidoEmUtc);

        // Busca e consumo da autorização por empresa e hash.
        builder.HasIndex(x => new
        {
            x.EmpresaId,
            x.TokenHash
        })
        .IsUnique()
        .HasDatabaseName(
            "UX_AutorizacoesAgendamentoPublico_EmpresaId_TokenHash");

        // Consultas e limpeza de autorizações expiradas.
        builder.HasIndex(x => x.ExpiraEmUtc);

        // Consultas por cliente.
        builder.HasIndex(x => new
        {
            x.EmpresaId,
            x.ClienteId
        });

        // Apoio à consulta de autorizações consumidas.
        builder.HasIndex(x => x.ConsumidoEmUtc);
    }
}
