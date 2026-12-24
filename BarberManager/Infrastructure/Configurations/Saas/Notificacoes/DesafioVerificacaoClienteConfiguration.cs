
using Domain.Entities.Notificacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Saas.Notificacoes;

public sealed class DesafioVerificacaoClienteConfiguration
    : IEntityTypeConfiguration<DesafioVerificacaoCliente>
{
    public void Configure(
        EntityTypeBuilder<DesafioVerificacaoCliente> builder)
    {
        builder.ToTable("DesafiosVerificacaoCliente", "Saas");

        builder.HasKey(x => x.Id);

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

        builder.Property(x => x.Finalidade)
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TelefoneE164,
            x.Finalidade,
            x.Status
        })
        .HasDatabaseName("IX_DesafiosVerificacaoCliente_Telefone");

        builder.HasIndex(x => new
        {
            x.TelefoneE164,
            x.Finalidade
        })
        .IsUnique()
        .HasFilter("[Status] = 0")
        .HasDatabaseName("UX_DesafiosVerificacaoCliente_Pendente");

        builder.HasIndex(x => new
        {
            x.Status,
            x.ExpiraEmUtc
        })
        .HasDatabaseName("IX_DesafiosVerificacaoCliente_Expiracao");
    }
}
