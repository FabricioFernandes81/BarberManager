
using Domain.Entities.Notificacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Saas.Notificacoes;

public sealed class EnvioOtpInstitucionalConfiguration
    : IEntityTypeConfiguration<EnvioOtpInstitucional>
{
    public void Configure(
        EntityTypeBuilder<EnvioOtpInstitucional> builder)
    {
        builder.ToTable("EnviosOtpInstitucionais", "Saas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OutboxEventId)
            .IsRequired();

        builder.Property(x => x.DesafioId)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.InicioProcessamentoUtc)
            .IsRequired();

        builder.Property(x => x.LeaseExpiraEmUtc)
            .IsRequired();

        builder.Property(x => x.ProviderMessageId)
            .HasMaxLength(200);

        builder.Property(x => x.Erro)
            .HasMaxLength(2000);

        // Um evento só pode ter um registro de processamento.
        builder.HasIndex(x => x.OutboxEventId)
            .IsUnique()
            .HasDatabaseName(
                "UX_EnviosOtpInstitucionais_OutboxEventId");

        builder.HasIndex(x => new
        {
            x.Status,
            x.LeaseExpiraEmUtc
        })
        .HasDatabaseName(
            "IX_EnviosOtpInstitucionais_Status_Lease");
    }
}
