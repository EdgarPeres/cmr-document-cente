namespace GeradorPromissoria.Services;

public sealed class ValorPorExtensoService : IValorPorExtensoService
{
    private static readonly string[] Unidades =
    [
        string.Empty, "um", "dois", "tres", "quatro", "cinco", "seis", "sete", "oito", "nove"
    ];

    private static readonly string[] DezADezenove =
    [
        "dez", "onze", "doze", "treze", "quatorze", "quinze", "dezesseis", "dezessete", "dezoito", "dezenove"
    ];

    private static readonly string[] Dezenas =
    [
        string.Empty, string.Empty, "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa"
    ];

    private static readonly string[] Centenas =
    [
        string.Empty, "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos"
    ];

    public string Converter(decimal valor)
    {
        if (valor < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valor), "O valor nao pode ser negativo.");
        }

        var arredondado = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
        var reais = (long)decimal.Truncate(arredondado);
        var centavos = (int)((arredondado - reais) * 100);

        var partes = new List<string>();

        if (reais > 0)
        {
            partes.Add($"{ConverterInteiro(reais)} {(reais == 1 ? "real" : "reais")}");
        }

        if (centavos > 0)
        {
            partes.Add($"{ConverterAte999(centavos)} {(centavos == 1 ? "centavo" : "centavos")}");
        }

        return partes.Count == 0
            ? "zero reais"
            : string.Join(" e ", partes);
    }

    private static string ConverterInteiro(long valor)
    {
        if (valor == 0)
        {
            return "zero";
        }

        var milhoes = valor / 1_000_000;
        var milhares = valor % 1_000_000 / 1_000;
        var resto = (int)(valor % 1_000);
        var partes = new List<string>();

        if (milhoes > 0)
        {
            partes.Add($"{ConverterAte999((int)milhoes)} {(milhoes == 1 ? "milhao" : "milhoes")}");
        }

        if (milhares > 0)
        {
            partes.Add(milhares == 1 ? "mil" : $"{ConverterAte999((int)milhares)} mil");
        }

        if (resto > 0)
        {
            partes.Add(ConverterAte999(resto));
        }

        return string.Join(" e ", partes);
    }

    private static string ConverterAte999(int valor)
    {
        if (valor == 0)
        {
            return string.Empty;
        }

        if (valor == 100)
        {
            return "cem";
        }

        var centena = valor / 100;
        var dezenaUnidade = valor % 100;
        var partes = new List<string>();

        if (centena > 0)
        {
            partes.Add(Centenas[centena]);
        }

        if (dezenaUnidade is >= 10 and <= 19)
        {
            partes.Add(DezADezenove[dezenaUnidade - 10]);
        }
        else
        {
            var dezena = dezenaUnidade / 10;
            var unidade = dezenaUnidade % 10;

            if (dezena > 0)
            {
                partes.Add(Dezenas[dezena]);
            }

            if (unidade > 0)
            {
                partes.Add(Unidades[unidade]);
            }
        }

        return string.Join(" e ", partes);
    }
}
