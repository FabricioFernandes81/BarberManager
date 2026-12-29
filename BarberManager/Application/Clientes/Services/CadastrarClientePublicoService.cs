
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
using Domain.Entities.Notificacoes;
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

    private readonly IRepositorioAutorizacaoAgendamentoPublico
        _repositorioAutorizacaoAgendamento;

    private readonly IConsultaUsuarioIdentity _consultaIdentity;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly ILogger<CadastrarClientePublicoService> _logger;

    public CadastrarClientePublicoService(
        UserManager<Usuario> userManager,
        IRepositorioCliente repositorioCliente,
        IRepositorioBarbeariaPublica repositorioBarbearia,
        IRepositorioAutorizacaoCadastroClientePublico repositorioAutorizacao,
        IRepositorioAutorizacaoAgendamentoPublico
            repositorioAutorizacaoAgendamento,
        IConsultaUsuarioIdentity consultaIdentity,
        IUnitOfWorkFactory unitOfWorkFactory,
        ILogger<CadastrarClientePublicoService> logger)
    {
        _userManager = userManager;
        _repositorioCliente = repositorioCliente;
        _repositorioBarbearia = repositorioBarbearia;
        _repositorioAutorizacao = repositorioAutorizacao;
        _repositorioAutorizacaoAgendamento =
            repositorioAutorizacaoAgendamento;
        _consultaIdentity = consultaIdentity;
        _unitOfWorkFactory = unitOfWorkFactory;
        _logger = logger;
    }

    public async Task<CadastrarClientePublicoResultadoDto> CadastrarAsync(
        CadastrarClientePublicoCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // 1. Validar e normalizar os dados cadastrais.

        var telefone = NormalizarTelefone(command.Telefone);
        var cpf = NormalizarCpf(command.Cpf);
        var email = NormalizarEmail(command.Email);

        ValidarCpf(cpf);

        if (string.IsNullOrWhiteSpace(command.NomeCompleto))
            throw Erro("O nome completo é obrigatório.");

        var partesNome = command.NomeCompleto
            .Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (partesNome.Length == 0)
            throw Erro("O nome completo é obrigatório.");

        var nome = partesNome[0];

        var sobrenome = partesNome.Length > 1
            ? string.Join(" ", partesNome.Skip(1))
            : null;

        // 2. Validar os dados da intenção de agendamento.

        if (command.ServicoId == Guid.Empty)
            throw Erro("Serviço não informado.");

        if (command.ProfissionalId == Guid.Empty)
            throw Erro("Profissional não informado.");

        if (command.DataHoraInicio <= DateTimeOffset.UtcNow)
            throw Erro("O horário do agendamento deve ser futuro.");

        // 3. Validar o token de autorização do cadastro.

        if (string.IsNullOrWhiteSpace(command.TokenAutorizacaoPublica))
            throw Erro("Token de autorização não informado.");

        var tokenCadastroHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    command.TokenAutorizacaoPublica.Trim())));

        // 4. Resolver a empresa pelo slug.

        var empresaId =
            await _repositorioBarbearia.ObterEmpresaIdAtivaPorSlugAsync(
                command.Slug.Trim(),
                cancellationToken);

        if (empresaId is null)
            throw Erro("Barbearia não encontrada ou indisponível.");

        // 5. Localizar contas Identity pelo telefone e e-mail.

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

        if (usuarioTelefone is not null &&
            usuarioEmail is not null &&
            usuarioTelefone.Id != usuarioEmail.Id)
        {
            throw Erro(
                "O telefone e o e-mail informados pertencem a contas diferentes.");
        }


        if (usuarioTelefone is null && usuarioEmail is not null)
        {
            // A conta encontrada pelo e-mail somente poderá ser recuperada
            // se o telefone da conta corresponder ao telefone validado pelo OTP.

            var telefoneConta = NormalizarTelefoneParaComparacao(
                usuarioEmail.PhoneNumber);

            var telefoneVerificado = NormalizarTelefoneParaComparacao(
                telefone);

            if (string.IsNullOrWhiteSpace(telefoneConta) ||
                telefoneConta != telefoneVerificado)
            {
                throw Erro(
                    "Já existe uma conta com este e-mail, mas o telefone " +
                    "informado não corresponde ao telefone cadastrado. " +
                    "Entre na sua conta ou realize a recuperação de acesso.");
            }

            // Recuperar a conta existente.
            usuarioTelefone = usuarioEmail;
        }

        var usuario = usuarioTelefone;

        var usuarioCriado = false;

        var emailAnterior = usuario?.Email;

        var telefoneConfirmadoAnterior =
            usuario?.PhoneNumberConfirmed ?? false;

        var emailFoiAtualizado = false;

        // 6. Iniciar a transação operacional.

        await using var unitOfWork =
            _unitOfWorkFactory.Create(TransactionContext.Operacional);

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // 7. Consumir a autorização do cadastro público.

            var autorizacaoCadastro =
                await _repositorioAutorizacao.ConsumirSeValidaAsync(
                    empresaId.Value,
                    telefone,
                    tokenCadastroHash,
                    DateTime.UtcNow,
                    cancellationToken);

            if (autorizacaoCadastro is null)
            {
                throw Erro(
                    "Autorização inválida, expirada ou já utilizada.");
            }

            // 8. Criar ou atualizar a conta Identity.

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
                // Não permitir substituir silenciosamente um e-mail existente.

                if (!string.IsNullOrWhiteSpace(usuario.Email) &&
                    !string.Equals(
                        usuario.Email.Trim(),
                        email,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw Erro(
                        "O e-mail informado é diferente do e-mail da conta existente.");
                }

                usuario.PhoneNumberConfirmed = true;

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

            // 9. Verificar se o CPF já pertence a outro cliente.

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

            // 10. Localizar o perfil operacional.

            var cliente =
                await _repositorioCliente.ObterPorUsuarioIdAsync(
                    usuario.Id,
                    cancellationToken);

            var clienteExistente = cliente is not null;

            if (clienteExistente)
            {
                if (!cliente!.Ativo)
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

                // 11. Validar o vínculo com a empresa.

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
            }
            else
            {
                // 12. Criar o perfil operacional e o vínculo.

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
            }

            // 13. Emitir autorização para o agendamento.

            // Este método apenas adiciona a entidade ao DbContext.
            // Não abre outra transação e não executa commit.

            var autorizacaoAgendamento =
                await EmitirAutorizacaoAgendamentoAsync(
                    empresaId.Value,
                    cliente!.Id,
                    command,
                    cancellationToken);

            // 14. Confirmar a transação operacional.

            // O cadastro, o vínculo e a autorização de agendamento
            // serão persistidos na mesma transação.

            await unitOfWork.CommitTransactionAsync(
                cancellationToken);

            _logger.LogInformation(
                "Cadastro público concluído. ClienteId: {ClienteId}, EmpresaId: {EmpresaId}, ClienteExistente: {ClienteExistente}",
                cliente.Id,
                empresaId.Value,
                clienteExistente);

            // 15. Retornar o token somente depois do commit.

            return Sucesso(
                cliente.Id,
                clienteExistente,
                autorizacaoAgendamento.Token,
                autorizacaoAgendamento.ExpiraEmUtc);
        }
        catch
        {
            // 16. Reverter a transação operacional.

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

            // 17. Compensar operações realizadas no Identity.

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

    private async Task<(string Token, DateTime ExpiraEmUtc)>
        EmitirAutorizacaoAgendamentoAsync(
            Guid empresaId,
            Guid clienteId,
            CadastrarClientePublicoCommand command,
            CancellationToken cancellationToken)
    {
        // Gerar token criptograficamente seguro.

        var tokenBytes = RandomNumberGenerator.GetBytes(32);

        var token = Convert.ToBase64String(tokenBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        // Armazenar somente o hash SHA-256.

        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(token)));

        var expiraEmUtc = DateTime.UtcNow.AddMinutes(10);

        var autorizacao = new AutorizacaoAgendamentoPublico
        {
            EmpresaId = empresaId,
            ClienteId = clienteId,
            ServicoId = command.ServicoId,
            ProfissionalId = command.ProfissionalId,
            DataHoraInicio = command.DataHoraInicio,
            TokenHash = tokenHash,
            ExpiraEmUtc = expiraEmUtc
        };

        await _repositorioAutorizacaoAgendamento.AdicionarAsync(
            autorizacao,
            cancellationToken);

        return (token, expiraEmUtc);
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

            var resultado =
                await _userManager.DeleteAsync(usuario);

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
            usuario.PhoneNumberConfirmed = telefoneConfirmadoAnterior;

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
        if (string.IsNullOrWhiteSpace(telefone))
            throw Erro("Telefone obrigatório.");

        var numeros = new string(
            telefone.Where(char.IsDigit).ToArray());

        if (numeros.StartsWith("55"))
            numeros = numeros[2..];

        if (numeros.Length != 11 || numeros[2] != '9')
        {
            throw Erro(
                "Informe um celular brasileiro válido com DDD.");
        }

        return $"+55{numeros}";
    }

    private static string NormalizarCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw Erro("CPF obrigatório.");

        return new string(
            cpf.Where(char.IsDigit).ToArray());
    }

    private static string NormalizarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw Erro("E-mail obrigatório.");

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
        bool clienteExistente,
        string tokenAutorizacaoAgendamento,
        DateTime expiraEmUtc)
    {
        return new CadastrarClientePublicoResultadoDto(
            true,
            clienteExistente ? "ClienteExistente" : "ClienteCriado",
            clienteExistente
                ? "Cliente localizado e vinculado à barbearia."
                : "Cliente cadastrado com sucesso.",
            clienteId,
            clienteExistente,
            tokenAutorizacaoAgendamento,
            expiraEmUtc);
    }

    private static CustomValidationException Erro(string mensagem)
        => new(new[] { mensagem });


    private static string NormalizarTelefoneParaComparacao(
        string? telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            return string.Empty;

        var numeros = new string(
            telefone.Where(char.IsDigit).ToArray());

        if (numeros.StartsWith("55") && numeros.Length == 13)
            numeros = numeros[2..];

        return numeros;
    }



}

