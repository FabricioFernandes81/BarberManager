using Application.Clientes.DTOs;
using Application.Common.Exceptions;
using Application.Common.Middlewares.Handler;
using Application.Interfaces.Clientes;
using System.ComponentModel.DataAnnotations;

namespace Application.Clientes.Commands.Handlers;

public sealed class CadastrarClientePublicoHandler
    : ICommandHandler<
        CadastrarClientePublicoCommand,
        CadastrarClientePublicoResultadoDto>
{
    private readonly ICadastrarClientePublicoService _service;

    public CadastrarClientePublicoHandler(
        ICadastrarClientePublicoService service)
    {
        _service = service;
    }

    public async Task<CadastrarClientePublicoResultadoDto> Handle(
        CadastrarClientePublicoCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(command.Slug))
            erros.Add("A identificação da barbearia é obrigatória.");

        if (string.IsNullOrWhiteSpace(command.NomeCompleto))
            erros.Add("O nome completo é obrigatório.");

        if (command.NomeCompleto?.Trim().Length > 150)
            erros.Add("O nome completo deve possuir no máximo 150 caracteres.");

        if (string.IsNullOrWhiteSpace(command.Telefone))
            erros.Add("O telefone é obrigatório.");

        if (string.IsNullOrWhiteSpace(command.Cpf))
            erros.Add("O CPF é obrigatório.");

        if (string.IsNullOrWhiteSpace(command.Email))
        {
            erros.Add("O e-mail é obrigatório.");
        }
        else if (!new EmailAddressAttribute().IsValid(command.Email))
        {
            erros.Add("O e-mail informado é inválido.");
        }

        if (string.IsNullOrWhiteSpace(command.TokenAutorizacaoPublica))
            erros.Add("A autorização de verificação do telefone é obrigatória.");

        if (erros.Count > 0)
            throw new CustomValidationException(erros);

        return await _service.CadastrarAsync(
            command,
            cancellationToken);
    }
}