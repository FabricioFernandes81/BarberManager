
using Application.Common.Pagination;
using Application.Dispatcher;
using Application.Saas.Assinaturas.DTOs;
using Application.Saas.Assinaturas.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Saas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "fatura.visualizar")]
    public class FaturaController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;

        public FaturaController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpGet]
        [ProducesResponseType(
            typeof(PagedResponse<List<GetFaturaGlobalDto>>),
            StatusCodes.Status200OK)]
        public async Task<ActionResult> Listar(
            [FromQuery] PaginationFilter filter,
            CancellationToken cancellationToken)
        {
            var resultado = await _dispatcher.Query<
                GetFaturasGlobalQuery,
                PagedResponse<List<GetFaturaGlobalDto>>>(
                    new GetFaturasGlobalQuery
                    {
                        PageNumber = filter.PageNumber,
                        PageSize = filter.PageSize,
                        SearchTerm = filter.SearchTerm,
                        Status = filter.Status,
                        Route = Request.Path.Value
                    },
                    cancellationToken);

            return Ok(resultado);
        }
    }
}
