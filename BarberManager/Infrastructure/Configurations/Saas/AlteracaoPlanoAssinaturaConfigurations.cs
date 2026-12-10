using Domain.Entities.Common.Enuns;
using Domain.Entities.Saas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Saas
{
    public class AlteracaoPlanoAssinaturaConfigurations
        : IEntityTypeConfiguration<AlteracaoPlanoAssinatura>
    {
        public void Configure(
            EntityTypeBuilder<AlteracaoPlanoAssinatura> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ValorAnterior)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ValorSolicitado)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DataSolicitacao)
                .IsRequired();

            builder.Property(x => x.DataEfetivacaoPrevista)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired()
                .HasDefaultValue(StatusAlteracaoPlano.Pendente);

            builder.HasOne(x => x.Assinatura)
                .WithMany()
                .HasForeignKey(x => x.AssinaturaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PlanoAnterior)
                .WithMany()
                .HasForeignKey(x => x.PlanoAnteriorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PlanoSolicitado)
                .WithMany()
                .HasForeignKey(x => x.PlanoSolicitadoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.AssinaturaId,
                x.DataSolicitacao
            });

            builder.HasIndex(x => new
            {
                x.AssinaturaId,
                x.Status
            });

            builder.HasIndex(x => x.AssinaturaId)
    .IsUnique()
    .HasFilter("[Status] = 1");
        }
    }
}