using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Empresas;
using Application.Saas.Pagamentos.DTOs;

namespace Application.Saas.Pagamentos.Queries.Handlers
{
    public class ObterDetalhesFaturaHandler :
        IQueryHandler<ObterDetalhesFaturaQuery, ObterDetalhesFaturaDto?>
    {
        private readonly IRepositorioPagamento _repositorioPagamento;

        public ObterDetalhesFaturaHandler(
            IRepositorioPagamento repositorioPagamento)
        {
            _repositorioPagamento = repositorioPagamento;
        }

        public async Task<ObterDetalhesFaturaDto?> Handle(
            ObterDetalhesFaturaQuery query,
            CancellationToken cancellationToken)
        {
            if (query.FaturaId == Guid.Empty)
            {
                throw new CustomValidationException(
                    new[] { "O identificador da fatura é obrigatório." });
            }

            var fatura = await _repositorioPagamento
                .ObterFaturaComTentativasAsync(
                    query.FaturaId,
                    cancellationToken);

            if (fatura is null)
                return null;

            return new ObterDetalhesFaturaDto
            {
                FaturaId = fatura.Id,
                AssinaturaId = fatura.AssinaturaId,
                Valor = fatura.Valor,
                Status = fatura.Status.ToString(),
                Vencimento = fatura.Vencimento,
                DataPagamento = fatura.DataPagamento,
                PeriodoInicio = fatura.PeriodoInicio,
                PeriodoFim = fatura.PeriodoFim,
                ReferenciaGateway = fatura.ReferenciaGateway,

                Transacoes = fatura.TransacoesPagamento
                    .OrderByDescending(t => t.DataCadastro)
                    .Select(t => new TransacaoFaturaDto
                    {
                        Id = t.Id,
                        Provedor = t.Provedor,
                        ReferenciaGateway = t.ReferenciaGateway,
                        ReferenciaClienteAsaas = t.ReferenciaClienteAsaas,
                        Valor = t.Valor,
                        MetodoPagamento = t.MetodoPagamento.ToString(),
                        Status = t.Status.ToString(),
                        DataCadastro = t.DataCadastro,
                        DataProcessamento = t.DataProcessamento,
                        CodigoErro = t.CodigoErro,
                        MensagemErro = t.MensagemErro
                    })
                    .ToList()
            };
        }
    }
}