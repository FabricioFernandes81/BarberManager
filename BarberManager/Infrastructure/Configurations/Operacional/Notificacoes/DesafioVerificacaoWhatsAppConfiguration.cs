using Domain.Entities.Notificacoes;
using Domain.Entities.Common.Enuns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Operacional.Notificacoes;

public sealed class DesafioVerificacaoWhatsAppConfiguration
    : IEntityTypeConfiguration<DesafioVerificacaoWhatsApp>
{
    public void Configure(
        EntityTypeBuilder<DesafioVerificacaoWhatsApp> builder)
    {
        builder.ToTable("DesafiosVerificacaoWhatsApp");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmpresaId)
            .IsRequired();

        builder.Property(x => x.TelefoneE164)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CodigoHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.CodigoProtegido)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Tentativas)
            .IsRequired();

        builder.Property(x => x.ExpiraEmUtc)
            .IsRequired();

        builder.Property(x => x.DataConfirmacaoUtc);

        builder.Property(x => x.UltimoEnvioEmUtc);

        builder.Property(x => x.BloqueadoAteUtc);

        // Consulta dos desafios de um telefone dentro da empresa.
        builder.HasIndex(x => new
        {
            x.EmpresaId,
            x.TelefoneE164,
            x.Status
        });

        // Garante apenas um desafio pendente por telefone e empresa.
        builder.HasIndex(x => new
        {
            x.EmpresaId,
            x.TelefoneE164,
            x.Finalidade
        })
   .IsUnique()
   .HasFilter("[Status] = 0");

        // Apoia a rotina de expiração de desafios.
        builder.HasIndex(x => new
        {
            x.Status,
            x.ExpiraEmUtc
        });

        builder.Property(x => x.Finalidade)
    .HasConversion<int>()
    .HasDefaultValue(
        FinalidadeDesafioVerificacaoWhatsApp.ConfiguracaoWhatsApp)
    .IsRequired();
    }
}