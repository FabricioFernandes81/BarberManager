namespace Application.Interfaces.Notificacoes;

public interface IProtecaoCodigoVerificacaoWhatsApp
{
    string Proteger(string codigo);

    string Desproteger(string codigoProtegido);
}