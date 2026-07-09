using System.Text.RegularExpressions;

namespace GeradorPromissoria.Helpers;

public static partial class CpfHelper
{
    public static string Formatar(string cpf)
    {
        var digitos = ApenasDigitosRegex().Replace(cpf, string.Empty);

        return digitos.Length == 11
            ? $"{digitos[..3]}.{digitos.Substring(3, 3)}.{digitos.Substring(6, 3)}-{digitos[9..]}"
            : cpf.Trim();
    }

    [GeneratedRegex(@"\D")]
    private static partial Regex ApenasDigitosRegex();
}
