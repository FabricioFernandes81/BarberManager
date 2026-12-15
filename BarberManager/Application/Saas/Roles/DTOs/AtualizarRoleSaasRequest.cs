using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Saas.Roles.DTOs
{
    public sealed record AtualizarRoleSaasRequest(
     string Nome,
     string? Descricao,
     IReadOnlyCollection<Guid> PermissaoIds);
}
