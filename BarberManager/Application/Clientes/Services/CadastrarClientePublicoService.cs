
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Application.Clientes.Commands;
using Application.Clientes.DTOs;
using Application.Common;
using Application.Common.Exceptions;
using Application.Common.Transactions;
using Application.Interfaces.Clientes;
using Application.Interfaces.Empresas;
using Application.Interfaces.Notificacoes;
using Domain.Entities.AuthUsers;
using Domain.Entities.Clientes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Clientes.Services;

public sealed class CadastrarClientePublicoService
    : ICadastrarClientePublicoService
{
    private readonly UserManager<Usuario> _userManager;
    private readonly IRepositorioCliente _repositorioCliente;
    private readonly IRepositorioBarbeariaPublica _repositorioBarbearia;
    private readonly IRepositorioAutorizacaoCadastroClientePublico
        _repositorioAutorizacao;
    private readonly IConsultaUsuarioIdentity _consultaIdentity;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly ILogger<CadastrarClientePublicoService> _logger;

    public CadastrarClientePublicoService(
        UserManager<Usuario> userManager,
        IRepositorioCliente repositorioCliente,
        IRepositorioBarbeariaPublica repositorioBarbearia,
        IRepositorioAutorizacaoCadastroClientePublico repositorioAutorizacao,
        IConsultaUsuarioIdentity consultaIdentity,
        IUnitOfWorkFactory unitOfWorkFactory,
        ILogger<CadastrarClientePublicoService> logger)
    {
        _userManager = userManager;
        _repositorioCliente = repositorioCliente;
        _repositorioBarbearia = repositorioBarbearia;
        _repositorioAutorizacao = repositorioAutorizacao;
        _consultaIdentity = consultaIdentity;
        _unitOfWorkFactory = unitOfWorkFactory;
        _logger = logger;
    }

    public async Task<CadastrarClientePublicoResultadoDto> CadastrarAsync(
        CadastrarClientePublicoCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // 1. Normalizar e validar os dados.
        var telefone = NormalizarTelefone(command.Telefone);
        var cpf = NormalizarCpf(command.Cpf);
        var email = NormalizarEmail(command.Email);

        ValidarCpf(cpf);

        var partesNome = command.NomeCompleto
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (partesNome.Length == 0)
            throw Erro("O nome completo é obrigatório.");

        var nome = partesNome[0];

        var sobrenome = partesNome.Length > 1
            ? string.Join(" ", partesNome.Skip(1))
            : null;

        // 2. Resolver a empresa pelo slug.
        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                command.Slug.Trim(),
                cancellationToken);

        if (empresaId is null)
            throw Erro("Barbearia não encontrada ou indisponível.");

        // 3. Preparar o hash do token.
        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    command.TokenAutorizacaoPublica.Trim())));

        // 4. Localizar contas pelo telefone e e-mail.
        var usuariosTelefone =
            await _consultaIdentity.ObterUsuariosPorTelefoneAsync(
                telefone,
                cancellationToken);

        var usuariosEmail =
            await _consultaIdentity.ObterUsuariosPorEmailAsync(
                email,
                cancellationToken);

        if (usuariosTelefone.Count > 1)
            throw Erro(
                "Existe mais de uma conta associada ao telefone informado.");

        if (usuariosEmail.Count > 1)
            throw Erro(
                "Existe mais de uma conta associada ao e-mail informado.");

        var usuarioTelefone = usuariosTelefone.SingleOrDefault();
        var usuarioEmail = usuariosEmail.SingleOrDefault();

        // Telefone e e-mail não podem identificar contas diferentes.
        if (usuarioTelefone is not null &&
            usuarioEmail is not null &&
            usuarioTelefone.Id != usuarioEmail.Id)
        {
            throw Erro(
                "O telefone e o e-mail informados pertencem a contas diferentes.");
        }

        // O e-mail não pode ser utilizado para assumir outra conta.
        if (usuarioTelefone is null && usuarioEmail is not null)
        {
            throw Erro(
                "O e-mail informado já pertence a outra conta.");
        }

        var usuario = usuarioTelefone;
        var usuarioCriado = false;

        var emailAnterior = usuario?.Email;
        var telefoneConfirmadoAnterior =
            usuario?.PhoneNumberConfirmed ?? false;

        var emailFoiAtualizado = false;

        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.Operacional);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // 5. Consumir a autorização dentro da transação operacional.
            var autorizacao =
                await _repositorioAutorizacao.ConsumirSeValidaAsync(
                    empresaId.Value,
                    telefone,
                    tokenHash,
                    DateTime.UtcNow,
                    cancellationToken);

            if (autorizacao is null)
            {
                throw Erro(
                    "Autorização inválida, expirada ou já utilizada.");
            }

            // 6. Criar ou atualizar a conta Identity.
            if (usuario is null)
            {
                usuario = new Usuario
                {
                    Id = Guid.NewGuid(),
                    UserName = telefone,
                    PhoneNumber = telefone,
                    PhoneNumberConfirmed = true,
                    Email = email,
                    EmailConfirmed = false
                };

                var resultadoCriacao =
                    await _userManager.CreateAsync(usuario);

                if (!resultadoCriacao.Succeeded)
                {
                    _logger.LogWarning(
                        "Falha ao criar conta Identity. Erros: {Errors}",
                        string.Join(
                            "; ",
                            resultadoCriacao.Errors.Select(x => x.Code)));

                    throw Erro(
                        "Não foi possível criar a conta do cliente.");
                }

                usuarioCriado = true;
            }
            else
            {
                // Não substituir silenciosamente um e-mail existente.
                if (!string.IsNullOrWhiteSpace(usuario.Email) &&
                    !string.Equals(
                        usuario.Email.Trim(),
                        email,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw Erro(
                        "O e-mail informado é diferente do e-mail da conta existente.");
                }

                // A confirmação OTP comprova a posse do telefone.
                usuario.PhoneNumberConfirmed = true;

                // Se a conta não possui e-mail, associar o informado.
                // A confirmação do e-mail continua pendente.
                if (string.IsNullOrWhiteSpace(usuario.Email))
                    usuario.Email = email;

                var resultadoAtualizacao =
                    await _userManager.UpdateAsync(usuario);

                if (!resultadoAtualizacao.Succeeded)
                {
                    throw Erro(
                        "Não foi possível atualizar os dados da conta.");
                }

                emailFoiAtualizado = true;
            }

            // 7. Verificar CPF em outros perfis.
            var cpfEmUso =
                await _repositorioCliente.ExisteCpfEmOutroClienteAsync(
                    cpf,
                    usuario.Id,
                    cancellationToken);

            if (cpfEmUso)
            {
                throw Erro(
                    "O CPF informado já está vinculado a outro cliente.");
            }

            // 8. Localizar perfil operacional.
            var cliente =
                await _repositorioCliente.ObterPorUsuarioIdAsync(
                    usuario.Id,
                    cancellationToken);

            if (cliente is not null)
            {
                if (!cliente.Ativo)
                    throw Erro("O perfil de cliente está inativo.");

                if (!string.IsNullOrWhiteSpace(cliente.Cpf))
                {
                    if (NormalizarCpf(cliente.Cpf) != cpf)
                    {
                        throw Erro(
                            "O CPF informado é diferente do CPF já cadastrado.");
                    }
                }
                else
                {
                    await _repositorioCliente.AtualizarCpfAsync(
                        cliente.Id,
                        cpf,
                        cancellationToken);
                }

                // 9. Verificar vínculo com a empresa.
                var vinculo =
                    await _repositorioCliente.ObterVinculoAsync(
                        cliente.Id,
                        empresaId.Value,
                        cancellationToken);

                if (vinculo is null)
                {
                    await _repositorioCliente.CriarVinculoAsync(
                        CriarVinculo(cliente.Id, empresaId.Value),
                        cancellationToken);
                }
                else if (!vinculo.Ativo)
                {
                    throw Erro(
                        "O vínculo com esta barbearia está inativo.");
                }

                await unitOfWork.CommitTransactionAsync(
                    cancellationToken);

                return Sucesso(cliente.Id, true);
            }

            // 10. Criar perfil e vínculo.
            cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuario.Id,
                Nome = nome,
                Sobrenome = sobrenome,
                Cpf = cpf,
                DataNascimento = null,
                Ativo = true
            };

            await _repositorioCliente.CriarComVinculoAsync(
                cliente,
                CriarVinculo(cliente.Id, empresaId.Value),
                cancellationToken);

            await unitOfWork.CommitTransactionAsync(
                cancellationToken);

            _logger.LogInformation(
                "Cadastro público concluído. ClienteId: {ClienteId}, EmpresaId: {EmpresaId}",
                cliente.Id,
                empresaId.Value);

            return Sucesso(cliente.Id, false);
        }
        catch
        {
            try
            {
                await unitOfWork.RollbackTransactionAsync(
                    CancellationToken.None);
            }
            catch (Exception rollbackException)
            {
                _logger.LogCritical(
                    rollbackException,
                    "Falha ao reverter a transação operacional do cadastro público.");
            }

            if (usuarioCriado && usuario is not null)
            {
                await CompensarUsuarioCriadoAsync(
                    usuario,
                    CancellationToken.None);
            }
            else if (emailFoiAtualizado && usuario is not null)
            {
                await RestaurarUsuarioExistenteAsync(
                    usuario,
                    emailAnterior,
                    telefoneConfirmadoAnterior);
            }

            throw;
        }
    }

    private async Task CompensarUsuarioCriadoAsync(
        Usuario usuario,
        CancellationToken cancellationToken)
    {
        try
        {
            var clientePersistido =
                await _repositorioCliente.ObterPorUsuarioIdAsync(
                    usuario.Id,
                    cancellationToken);

            if (clientePersistido is not null)
            {
                _logger.LogCritical(
                    "Conta Identity {UsuarioId} mantida porque existe perfil operacional {ClienteId}. Necessária reconciliação.",
                    usuario.Id,
                    clientePersistido.Id);

                return;
            }

            var resultado = await _userManager.DeleteAsync(usuario);

            if (!resultado.Succeeded)
            {
                _logger.LogCritical(
                    "Falha na compensação Identity {UsuarioId}: {Errors}",
                    usuario.Id,
                    string.Join(
                        "; ",
                        resultado.Errors.Select(x => x.Code)));
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "Falha ao executar compensação da conta Identity {UsuarioId}.",
                usuario.Id);
        }
    }

    private async Task RestaurarUsuarioExistenteAsync(
        Usuario usuario,
        string? emailAnterior,
        bool telefoneConfirmadoAnterior)
    {
        try
        {
            usuario.Email = emailAnterior;
            usuario.PhoneNumberConfirmed =
                telefoneConfirmadoAnterior;

            var resultado =
                await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                _logger.LogCritical(
                    "Falha ao restaurar conta Identity {UsuarioId}.",
                    usuario.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "Erro ao restaurar conta Identity {UsuarioId}.",
                usuario.Id);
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
        var numeros = new string(
            telefone.Where(char.IsDigit).ToArray());

        if (numeros.StartsWith("55"))
            numeros = numeros[2..];

        if (numeros.Length != 11 || numeros[2] != '9')
            throw Erro(
                "Informe um celular brasileiro válido com DDD.");

        return $"+55{numeros}";
    }

    private static string NormalizarCpf(string cpf)
    {
        return new string(
            cpf.Where(char.IsDigit).ToArray());
    }

    private static string NormalizarEmail(string email)
    {
        var normalizado = email.Trim();

        if (!new EmailAddressAttribute().IsValid(normalizado))
            throw Erro("O e-mail informado é inválido.");

        return normalizado;
    }

    private static void ValidarCpf(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            throw Erro("O CPF informado é inválido.");

        var numeros = cpf.Select(c => c - '0').ToArray();

        var soma = 0;

        for (var i = 0; i < 9; i++)
            soma += numeros[i] * (10 - i);

        var primeiro = soma % 11;
        primeiro = primeiro < 2 ? 0 : 11 - primeiro;

        if (numeros[9] != primeiro)
            throw Erro("O CPF informado é inválido.");

        soma = 0;

        for (var i = 0; i < 10; i++)
            soma += numeros[i] * (11 - i);

        var segundo = soma % 11;
        segundo = segundo < 2 ? 0 : 11 - segundo;

        if (numeros[10] != segundo)
            throw Erro("O CPF informado é inválido.");
    }

    private static CadastrarClientePublicoResultadoDto Sucesso(
        Guid clienteId,
        bool clienteExistente)
    {
        return new(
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
