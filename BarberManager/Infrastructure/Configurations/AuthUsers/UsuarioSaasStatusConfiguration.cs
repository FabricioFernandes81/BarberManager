using Domain.Entities.AuthUsers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.AuthUsers
{
    public sealed class UsuarioSaasStatusConfiguration
        : IEntityTypeConfiguration<UsuarioSaasStatus>
    {
        public void Configure(
            EntityTypeBuilder<UsuarioSaasStatus> builder)
        {
            builder.ToTable("UsuariosSaasStatus");

            builder.HasKey(x => x.UsuarioId);

            builder.Property(x => x.Ativo)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.DataAtualizacaoUtc)
                .IsRequired();

            builder.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}