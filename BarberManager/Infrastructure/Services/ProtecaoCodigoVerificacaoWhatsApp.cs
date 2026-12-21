using Application.Interfaces.Notificacoes;
using Microsoft.AspNetCore.DataProtection;

namespace Infrastructure.Services;

public sealed class ProtecaoCodigoVerificacaoWhatsApp
    : IProtecaoCodigoVerificacaoWhatsApp
{
    private readonly IDataProtector _protector;

    public ProtecaoCodigoVerificacaoWhatsApp(
        IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector(
            "BarberManager.VerificacaoWhatsApp.OTP.v1");
    }

    public string Proteger(string codigo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);

        return _protector.Protect(codigo);
    }

    public string Desproteger(string codigoProtegido)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigoProtegido);

        return _protector.Unprotect(codigoProtegido);
    }
}