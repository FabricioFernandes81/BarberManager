using Domain.Entities.AuthUsers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations.AuthUsers
{
    public class RolePermissaoDiretaConfiguration
      : IEntityTypeConfiguration<RolePermissaoDireta>
    {
        public void Configure(
            EntityTypeBuilder<RolePermissaoDireta> builder)
        {
            builder.ToTable("RolePermissaoDiretas", "Auth");

            builder.HasKey(x => new
            {
                x.RoleId,
                x.PermissaoId
            });

            builder.HasOne(x => x.Role)
                .WithMany(x => x.PermissoesDiretas)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Permissao)
                .WithMany()
                .HasForeignKey(x => x.PermissaoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
