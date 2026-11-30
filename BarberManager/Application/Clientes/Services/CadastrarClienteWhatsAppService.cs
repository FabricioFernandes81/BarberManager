using Application.Clientes.Commands;
using Application.Clientes.DTOs;
using Application.Common.Exceptions;
using Application.Interfaces.Clientes;
using Application.Interfaces.Notificacoes;
using Domain.Entities.AuthUsers;
using Domain.Entities.Clientes;
using Microsoft.AspNetCore.Identity;

using Microsoft.Extensions.Logging;

namespace Application.Clientes.Services;

public sealed class CadastrarClienteWhatsAppService
    : ICadastrarClienteWhatsAppService
{
    private readonly UserManager<Usuario> _userManager;
    private readonly IRepositorioCliente _repositorioCliente;
    private readonly IRepositorioConfiguracaoWhatsApp _repositorioConfiguracao;
    private readonly ILogger<CadastrarClienteWhatsAppService> _logger;

    public CadastrarClienteWhatsAppService(
        UserManager<Usuario> userManager,
        IRepositorioCliente repositorioCliente,
        IRepositorioConfiguracaoWhatsApp repositorioConfiguracao,
        ILogger<CadastrarClienteWhatsAppService> logger)
    {
        _userManager = userManager;
        _repositorioCliente = repositorioCliente;
        _repositorioConfiguracao = repositorioConfiguracao;
        _logger = logger;
    }

    public async Task<CadastrarClienteWhatsAppResultadoDto> CadastrarAsync(
        CadastrarClienteWhatsAppCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // 1. Resolver a empresa pela instância WhatsApp.

        var configuracao = await _repositorioConfiguracao
            .ObterPorInstanceNameAsync(
                command.InstanceName.Trim(),
                cancellationToken);

        if (configuracao is null || !configuracao.Ativo)
            throw Erro("Instância WhatsApp inválida ou inativa.");

        var empresaId = configuracao.EmpresaId;

        // 2. Normalizar os dados.

        var telefone = NormalizarTelefone(command.Telefone);
        var cpf = NormalizarCpf(command.Cpf);

        ValidarCpf(cpf);
        ValidarDataNascimento(command.DataNascimento);

        var nomePartes = command.NomeCompleto
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (nomePartes.Length == 0)
            throw Erro("O nome completo do cliente é obrigatório.");

        var nome = nomePartes[0];

        var sobrenome = nomePartes.Length > 1
            ? string.Join(" ", nomePartes.Skip(1))
            : null;

        // 3. Localizar usuário existente pelo telefone.

        var usuarios =  _userManager.Users
            .Where(x => x.PhoneNumber == telefone)
            .Take(2)
            .ToList();

        if (usuarios.Count > 1)
            throw Erro("Existe mais de uma conta associada ao telefone informado.");

        Usuario usuario;
        var usuarioCriado = false;

        if (usuarios.Count == 1)
        {
            usuario = usuarios[0];
        }
        else
        {
            // 4. Criar usuário Identity sem senha.
            // A ativação e definição de credenciais ocorrerão
            // em um fluxo posterior de confirmação.

            usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                UserName = telefone,
                PhoneNumber = telefone,
                PhoneNumberConfirmed = false,
                EmailConfirmed = false
            };

            var resultadoIdentity = await _userManager.CreateAsync(usuario);

            if (!resultadoIdentity.Succeeded)
            {
                _logger.LogWarning(
                    "Falha ao criar usuário Identity para cadastro WhatsApp. Erros: {Errors}",
                    string.Join("; ", resultadoIdentity.Errors.Select(x => x.Code)));

                throw Erro(
                    "Não foi possível criar a conta do cliente.");
            }

            usuarioCriado = true;
        }

        try
        {
            // 5. Verificar se o usuário já possui perfil Cliente.

            var cliente = await _repositorioCliente
                .ObterPorUsuarioIdAsync(
                    usuario.Id,
                    cancellationToken);

            if (cliente is null)
            {
                cliente = new Cliente
                {
                    Id = Guid.NewGuid(),
                    UsuarioId = usuario.Id,
                    Nome = nome,
                    Sobrenome = sobrenome,
                    Cpf = cpf,
                    DataNascimento = command.DataNascimento.Date,
                    Ativo = true
                };

                var vinculo = CriarVinculo(
                    cliente.Id,
                    empresaId);

                await _repositorioCliente.CriarComVinculoAsync(
                    cliente,
                    vinculo,
                    cancellationToken);

                _logger.LogInformation(
                    "Perfil de cliente criado via WhatsApp. ClienteId: {ClienteId}, EmpresaId: {EmpresaId}",
                    cliente.Id,
                    empresaId);

                return Sucesso(cliente.Id, false);
            }

            if (!cliente.Ativo)
                throw Erro("O perfil de cliente está inativo.");

            // 6. Verificar o vínculo com a empresa.

            var vinculoExistente = await _repositorioCliente
                .ObterVinculoAsync(
                    cliente.Id,
                    empresaId,
                    cancellationToken);

            if (vinculoExistente is null)
            {
                await _repositorioCliente.CriarVinculoAsync(
                    CriarVinculo(cliente.Id, empresaId),
                    cancellationToken);
            }
            else if (!vinculoExistente.Ativo)
            {
                throw Erro(
                    "O vínculo do cliente com esta barbearia está inativo. É necessária uma reativação autorizada.");
            }

            _logger.LogInformation(
                "Cliente existente reutilizado via WhatsApp. ClienteId: {ClienteId}, EmpresaId: {EmpresaId}",
                cliente.Id,
                empresaId);

            return Sucesso(cliente.Id, true);
        }
        catch
        {
            // Nunca excluir uma conta Identity preexistente.
            // A exclusão compensatória só se aplica à conta criada
            // exclusivamente por esta operação.

            if (usuarioCriado)
            {
                try
                {
                    var resultadoExclusao =
                        await _userManager.DeleteAsync(usuario);

                    if (!resultadoExclusao.Succeeded)
                    {
                        _logger.LogCritical(
                            "Falha na compensação da conta Identity {UsuarioId}.",
                            usuario.Id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(
                        ex,
                        "Erro ao compensar a conta Identity {UsuarioId}.",
                        usuario.Id);
                }
            }

            throw;
        }
    }

    private static ClienteEmpresa CriarVinculo(
        Guid clienteId,
        Guid empresaId)
    {
        return new ClienteEmpresa
        {
            Id = Guid.NewGuid(),
            ClienteId = clienteId,
            EmpresaId = empresaId,
            DataVinculo = DateTime.UtcNow,
            Ativo = true
        };
    }

    private static string NormalizarTelefone(string telefone)
    {
        var normalizado = new string(
            telefone.Where(char.IsDigit).ToArray());

        if (normalizado.Length < 10 || normalizado.Length > 15)
            throw Erro("O telefone informado é inválido.");

        return normalizado;
    }

    private static string NormalizarCpf(string cpf)
    {
        return new string(
            cpf.Where(char.IsDigit).ToArray());
    }

    private static void ValidarCpf(string cpf)
    {
        if (cpf.Length != 11 ||
            cpf.Distinct().Count() == 1)
        {
            throw Erro("O CPF informado é inválido.");
        }

        var numeros = cpf.Select(c => c - '0').ToArray();

        var soma = 0;

        for (var i = 0; i < 9; i++)
            soma += numeros[i] * (10 - i);

        var primeiroDigito = soma % 11;
        primeiroDigito = primeiroDigito < 2 ? 0 : 11 - primeiroDigito;

        if (numeros[9] != primeiroDigito)
            throw Erro("O CPF informado é inválido.");

        soma = 0;

        for (var i = 0; i < 10; i++)
            soma += numeros[i] * (11 - i);

        var segundoDigito = soma % 11;
        segundoDigito = segundoDigito < 2 ? 0 : 11 - segundoDigito;

        if (numeros[10] != segundoDigito)
            throw Erro("O CPF informado é inválido.");
    }

    private static void ValidarDataNascimento(DateTime dataNascimento)
    {
        if (dataNascimento == default ||
            dataNascimento.Date > DateTime.Today)
        {
            throw Erro("A data de nascimento informada é inválida.");
        }
    }

    private static CadastrarClienteWhatsAppResultadoDto Sucesso(
        Guid clienteId,
        bool clienteExistente)
    {
        return new CadastrarClienteWhatsAppResultadoDto(
            true,
            clienteExistente ? "ClienteExistente" : "ClienteCriado",
            clienteExistente
                ? "Cliente localizado e vinculado à barbearia."
                : "Cliente cadastrado com sucesso.",
            clienteId,
            clienteExistente);
    }

    private static CustomValidationException Erro(string mensagem)
        => new(new[] { mensagem });
}