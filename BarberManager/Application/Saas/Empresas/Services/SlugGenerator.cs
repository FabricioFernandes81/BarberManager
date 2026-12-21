using System.Globalization;
using System.Text;

namespace Application.Saas.Empresas.Services;

public static class SlugGenerator
{
    public static string Gerar(string nome, Guid empresaId)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome da empresa é obrigatório.",
                nameof(nome));

        var texto = nome.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder();

        foreach (var caractere in texto)
        {
            var categoria = CharUnicodeInfo.GetUnicodeCategory(caractere);

            if (categoria == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(caractere))
            {
                resultado.Append(
                    char.ToLowerInvariant(caractere));
            }
            else if (
                resultado.Length > 0 &&
                resultado[^1] != '-')
            {
                resultado.Append('-');
            }
        }

        var slugBase = resultado.ToString().Trim('-');

        if (string.IsNullOrWhiteSpace(slugBase))
            slugBase = "barbearia";

        // Sufixo derivado do identificador da empresa.
        // Evita colisões entre empresas com nomes iguais.
        var identificador = empresaId
            .ToString("N")[^8..];

        return $"{slugBase}-{identificador}";
    }
}