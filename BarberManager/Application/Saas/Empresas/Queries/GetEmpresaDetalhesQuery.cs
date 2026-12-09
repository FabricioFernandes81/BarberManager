namespace Application.Saas.Empresas.Queries
{
    public class GetEmpresaDetalhesQuery
    {
        public Guid EmpresaId { get; set; }

        public GetEmpresaDetalhesQuery(Guid empresaId)
        {
            EmpresaId = empresaId;
        }
    }
}