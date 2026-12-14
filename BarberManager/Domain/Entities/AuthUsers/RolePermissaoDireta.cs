using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.AuthUsers
{
    public class RolePermissaoDireta
    {
        public Guid RoleId { get; set; }

        public Guid PermissaoId { get; set; }

        public Roles Role { get; set; } = null!;

        public Permissao Permissao { get; set; } = null!;
    }
}
