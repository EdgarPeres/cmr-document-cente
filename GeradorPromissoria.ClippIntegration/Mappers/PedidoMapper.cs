using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Mappers;

internal static class PedidoMapper
{
    public static PedidoRecente Mapear(FbDataReader reader)
    {
        return new PedidoRecente
        {
            Id = reader.GetInt32(reader.GetOrdinal("ID")),
            Numero = ObterString(reader, "NUMERO"),
            Cliente = ObterString(reader, "CLIENTE"),
            CpfCnpj = ObterString(reader, "CPF_CNPJ"),
            Rg = ObterString(reader, "RG"),
            Endereco = ObterString(reader, "ENDERECO"),
            ValorTotal = ObterDecimal(reader, "VALOR_TOTAL"),
            QuantidadeParcelasDetalhadas = ObterInt32(reader, "QTD_PARCELAS"),
            NumeroParcelasPlano = ObterInt32(reader, "N_PARCELAS"),
            IntervaloParcelas = ObterInt32(reader, "INTERVALO"),
            IntervaloVariavelParcelas = ObterString(reader, "INTERVALO_VAR"),
            EntradaParcelamento = ObterString(reader, "ENTRADA"),
            DataPedido = ObterDateTime(reader, "DT_PEDIDO"),
            DataValidade = ObterDateTime(reader, "DT_VALIDA")
        };
    }

    public static PedidoParcela MapearParcela(FbDataReader reader)
    {
        return new PedidoParcela
        {
            Sequencia = ObterInt32(reader, "SEQUENCIA"),
            Valor = ObterDecimal(reader, "VALOR"),
            DataVencimento = ObterDateTime(reader, "DT_VENCTO")
        };
    }

    private static string ObterString(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    private static decimal ObterDecimal(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0m : Convert.ToDecimal(reader.GetValue(ordinal));
    }

    private static int ObterInt32(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));
    }

    private static DateTime ObterDateTime(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? DateTime.Today : Convert.ToDateTime(reader.GetValue(ordinal));
    }
}
