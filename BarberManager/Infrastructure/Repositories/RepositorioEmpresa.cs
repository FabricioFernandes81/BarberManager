using Application.Autenticacao.DTOs;
using Application.Interfaces.Empresas;
using Application.Saas.Empresas.DTOs;
using Application.Saas.Empresas.Enums;
using Application.Saas.Planos.DTOs;
using Domain.Entities.Common.Enuns;
using Domain.Entities.Saas;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class RepositorioEmpresa : IRepositorioEmpresa
    {

        private readonly BarbeariaSaasDbContext _dbContext;

        public RepositorioEmpresa(BarbeariaSaasDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultadoAlteracaoAcessoEmpresa> AlterarAcessoAsync(Guid empresaId, bool habilitarAcesso, string? motivo, CancellationToken cancellationToken = default)
        {
            var empresa = await _dbContext.Empresas
                 .FirstOrDefaultAsync(x => x.Id == empresaId, cancellationToken);

            if (empresa is null)
            {
                return ResultadoAlteracaoAcessoEmpresa.EmpresaNaoEncontrada;
            }

            if (empresa.Ativa == StatusGeral.Inativo)
            {
                return ResultadoAlteracaoAcessoEmpresa.EmpresaInativa;
            }
            if (habilitarAcesso)
            {
                if (empresa.Ativa == StatusGeral.Ativo && empresa.DataBloqueio is null)
                {
                    return ResultadoAlteracaoAcessoEmpresa.JaHabilitado;
                }
                empresa.Ativa = StatusGeral.Ativo;
                empresa.DataBloqueio = null;
                empresa.MotivoBloqueio = null;
            }
            else
            {
                if (empresa.Ativa == StatusGeral.Suspenso && empresa.DataBloqueio is not null)
            {
                return ResultadoAlteracaoAcessoEmpresa.JaSuspenso;
            }
            empresa.Ativa = StatusGeral.Suspenso;
            empresa.DataBloqueio = DateTime.UtcNow;
                empresa.MotivoBloqueio = motivo!.Trim();
        }
            empresa.DataAtualizacao = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return habilitarAcesso ? ResultadoAlteracaoAcessoEmpresa.Habilitado :
                ResultadoAlteracaoAcessoEmpresa.Suspenso;
        }

        public Task CriarCadastroAsync(Responsavel responsavel, Empresa empresa, Assinatura assinatura, CancellationToken cancellationToken = default)
        {
            empresa.Responsavel = responsavel;
            empresa.ResponsavelId = responsavel.Id;

            _dbContext.Responsaveis.Add(responsavel);
            _dbContext.Empresas.Add(empresa);
            _dbContext.Assinaturas.Add(assinatura);

            return Task.CompletedTask;
        }

     

        public async Task<bool> ExisteAsync(Guid empresaId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Empresas
                .AsNoTracking()
                .AnyAsync(empresa => empresa.Id == empresaId, cancellationToken);
        }

        public async Task<(List<GetListEmpresaDto> Empresas, int TotalRegistros)> ListarAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, string? Status, CancellationToken cancellationToken = default)
        {
            var queryEmpresa = _dbContext.Empresas
                .Include(x => x.Assinaturas)
                .ThenInclude(p => p.Plano)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = $"%{searchTerm}%";
                queryEmpresa = queryEmpresa.Where(c => c.NomeFantasia.Contains(term));
            }
            if(!string.IsNullOrWhiteSpace(Status) && Status != "Todos")
            {
                if(Enum.TryParse<StatusGeral>(Status, out var statusEnum)){

                    queryEmpresa = queryEmpresa.Where(s => s.Ativa == statusEnum);

                }
            }

            var recordTotal = await queryEmpresa.CountAsync();

            var sortQuery = sortBy switch
            {


                _=> queryEmpresa.OrderBy(c=>c.Id)
            };

            var itemsQuery = await sortQuery
                .Select(e=> new GetListEmpresaDto
                {
                    Id = e.Id.ToString(),
                    CNPJ = e.Cnpj,
                    NameFantasia = e.NomeFantasia,
                    Status = e.Ativa.ToString(),
                    Plano = e.Assinaturas.OrderByDescending(a=>a.DataInicio)
                    .Select(a=>a.Plano.Nome).FirstOrDefault()?? "Sem assinatura",
                  //  e.Assinaturas.Plano.Nome,
                    StatusAssinatura = e.Assinaturas.OrderByDescending(a=>a.DataInicio)
                    .Select(a=> a.Ativa.ToString()).FirstOrDefault() ?? "Sem assinatura",
                    //e.Assinaturas.Ativa.ToString()
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
                
            return (itemsQuery, recordTotal);
        }

        public async Task<List<PlanoPublicoDto>> ListarPlanosPublicosAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Planos
                .AsNoTracking()
                .Where(plano => plano.Ativo == StatusGeral.Ativo)
                .OrderBy(plano => plano.ValorMensal)
                .ThenBy(plano => plano.Nome)
                .Select(plano => new PlanoPublicoDto
                {
                    Id = plano.Id,
                    Nome = plano.Nome,
                    ValorMensal = plano.ValorMensal,
                    ValorAnual = plano.ValorAnual,
                    LimiteProfissionais = plano.LimiteProfissionais,
                    LimiteEmpresas = plano.LimiteEmpresas,
                    Modulos = (List<ModuloPlanoDto>)plano.Modulos
                    .Where(pm => pm.Modulo.Ativo == StatusGeral.Ativo)
                    .OrderBy(pm => pm.Modulo.Nome)
                    .Select(pm => new ModuloPlanoDto
                    {
                        Id = pm.Modulo.Id,
                        Nome = pm.Modulo.Nome,
                        Codigo = pm.Modulo.Codigo,
                        Descricao = pm.Modulo.Descricao

                    }).ToList()
                }).ToListAsync(cancellationToken);
        }

        public async Task<GetEmpresaDetalhesDto?> ObterDetalhesAsync(
      Guid empresaId,
      CancellationToken cancellationToken = default)
        {
            return await _dbContext.Empresas
                .AsNoTracking()
                .Where(e => e.Id == empresaId)
                .Select(e => new GetEmpresaDetalhesDto
                {
                    Id = e.Id,
                    RazaoSocial = e.RazaoSocial,
                    NomeFantasia = e.NomeFantasia,
                    CNPJ = e.Cnpj,
                    Email = e.Email,
                    Telefone = e.Telefone,
                    LogoUrl = e.LogoUrl,

                    Status = e.Ativa.ToString(),
                    DataBloqueio = e.DataBloqueio,
                    MotivoBloqueio = e.MotivoBloqueio,

                    Responsavel = e.Responsavel == null
                        ? null
                        : new ResponsavelEmpresaDto
                        {
                            Id = e.Responsavel.Id,
                            Nome = e.Responsavel.Nome,
                            Email = e.Responsavel.Email,
                            Telefone = e.Responsavel.Telefone,
                            CPF = e.Responsavel.Cpf
                        },

                    Assinatura = e.Assinaturas
                        .OrderByDescending(a => a.DataInicio)
                        .Select(a => new AssinaturaEmpresaDto
                        {
                            Id = a.Id,
                            Plano = a.Plano.Nome,
                            Status = a.Ativa.ToString(),
                            Valor = a.Valor,
                            PeriodicidadeCobranca = a.PeriodicidadeCobranca.ToString(),

                            DataInicio = a.DataInicio,
                            DataVencimento = a.DataVencimento,
                            DataUltimoPagamento = a.DataUltimoPagamento,
                            DataCancelamento = a.DataCancelamento,

                            RenovacaoAutomatica = a.RenovacaoAutomatica,
                            Trial = a.Trial,
                            DataFimTrial = a.DataFimTrial
                        })
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PlanoCadastroDto?> ObterPlanoAtivoAsync(Guid planoId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Planos
                .AsNoTracking()
                .Where(p => p.Id == planoId && p.Ativo == StatusGeral.Ativo)
                .Select(p => new PlanoCadastroDto(
                    p.Id,
                    p.Nome,
                    p.ValorMensal,
                    p.ValorAnual,
                    p.EhTrial,
                    p.DuracaoTrialDias
                    )).SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<EmpresaDisponivelLoginDto>>
    ObterEmpresasParaSelecaoAsync(
        IReadOnlyCollection<Guid> empresasIds,
        CancellationToken cancellationToken = default)
        {
            if (empresasIds.Count == 0)
                return Array.Empty<EmpresaDisponivelLoginDto>();

            return await _dbContext.Empresas
                .AsNoTracking()
                .Where(e =>
                    empresasIds.Contains(e.Id) &&
                    e.Ativa == StatusGeral.Ativo)
                .OrderBy(e => e.NomeFantasia)
                .Select(e => new EmpresaDisponivelLoginDto(
                    e.Id,
                    e.NomeFantasia,
                    e.Slug,
                    e.LogoUrl))
                .ToListAsync(cancellationToken);
        }
    }
}
