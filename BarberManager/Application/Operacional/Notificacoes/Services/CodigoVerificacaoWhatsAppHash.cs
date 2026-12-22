using System.Security.Cryptography;
using System.Text;

namespace Application.Operacional.Notificacoes.Services;

public static class CodigoVerificacaoWhatsAppHash
{
    public static string Calcular(
        Guid empresaId,
        Guid desafioId,
        string telefone,
        string codigo,
        string hashSecret)
    {
        if (string.IsNullOrWhiteSpace(hashSecret) ||
            hashSecret.Length < 32)
        {
            throw new InvalidOperationException(
                "A chave de hash do OTP não está configurada corretamente.");
        }

        var chave = Encoding.UTF8.GetBytes(hashSecret);

        var dados = Encoding.UTF8.GetBytes(
            $"{empresaId:N}|{desafioId:N}|{telefone}|{codigo}");

        var hash = HMACSHA256.HashData(chave, dados);

        return Convert.ToHexString(hash);
    }

    public static bool Comparar(
        string hashArmazenado,
        string hashCalculado)
    {
        try
        {
            var armazenado = Convert.FromHexString(hashArmazenado);
            var calculado = Convert.FromHexString(hashCalculado);

            return armazenado.Length == 32 &&
                   calculado.Length == 32 &&
                   CryptographicOperations.FixedTimeEquals(
                       armazenado,
                       calculado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}