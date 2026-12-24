using System;

using Domain.Entities.Notificacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Operacional.Notificacoes;

public sealed class AutorizacaoCadastroClientePublicoConfiguration
    : IEntityTypeConfiguration<AutorizacaoCadastroClientePublico>
{
    public void Configure(
        EntityTypeBuilder<AutorizacaoCadastroClientePublico> builder)
    {
        builder.ToTable("AutorizacoesCadastroClientePublico");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmpresaId)
            .IsRequired();

        builder.Property(x => x.DesafioId)
            .IsRequired();

        builder.Property(x => x.TelefoneE164)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.TokenHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.ExpiraEmUtc)
            .IsRequired();

        builder.Property(x => x.ConsumidoEmUtc);

        // Pesquisa da autorização por empresa, telefone e hash.
        builder.HasIndex(x => new
        {
            x.EmpresaId,
            x.TelefoneE164,
            x.TokenHash
        });

        // Apoia consultas e rotinas de limpeza de autorizações expiradas.
        builder.HasIndex(x => x.ExpiraEmUtc);

        // Facilita localizar autorizações ainda não consumidas.
        builder.HasIndex(x => x.ConsumidoEmUtc);

        builder.HasIndex(x => new
        {
            x.EmpresaId,
            x.DesafioId
        })
.IsUnique()
.HasDatabaseName(
    "UX_AutorizacoesCadastroClientePublico_EmpresaId_DesafioId");
    }
}

