
using System.Security.Cryptography;
using System.Text;

namespace Application.Saas.Notificacoes.Services;

public static class CodigoVerificacaoClienteHash
{
    public static string Calcular(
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

        // Domínio próprio para os códigos globais da plataforma.
        var dados = Encoding.UTF8.GetBytes(
            $"BarberManager|ClientePublico|v1|{desafioId:N}|{telefone}|{codigo}");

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
