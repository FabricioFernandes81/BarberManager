
using Application.Clientes.DTOs;
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Clientes;
using Microsoft.Extensions.Logging;

namespace Application.Clientes.Commands.Handlers;

public sealed class CadastrarClienteWhatsAppHandler
    : ICommandHandler<
        CadastrarClienteWhatsAppCommand,
        CadastrarClienteWhatsAppResultadoDto>
{
    private readonly ICadastrarClienteWhatsAppService _service;
    private readonly ILogger<CadastrarClienteWhatsAppHandler> _logger;

    public CadastrarClienteWhatsAppHandler(
        ICadastrarClienteWhatsAppService service,
        ILogger<CadastrarClienteWhatsAppHandler> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task<CadastrarClienteWhatsAppResultadoDto> Handle(
        CadastrarClienteWhatsAppCommand command,
        CancellationToken cancellationToken)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(command.InstanceName))
            erros.Add("A instância WhatsApp é obrigatória.");

        if (string.IsNullOrWhiteSpace(command.Telefone))
            erros.Add("O telefone do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(command.NomeCompleto))
            erros.Add("O nome completo do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(command.Cpf))
            erros.Add("O CPF do cliente é obrigatório.");

        if (command.DataNascimento == default)
            erros.Add("A data de nascimento é obrigatória.");
        else if (command.DataNascimento.Date > DateTime.UtcNow.Date)
            erros.Add("A data de nascimento não pode ser futura.");

        if (erros.Count > 0)
            throw new CustomValidationException(erros);

        cancellationToken.ThrowIfCancellationRequested();

        _logger.LogInformation(
            "Solicitação de cadastro de cliente via WhatsApp recebida.");

        return await _service.CadastrarAsync(
            command,
            cancellationToken);
    }
}
