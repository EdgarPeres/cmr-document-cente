using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Mappers;

internal static class EmpresaMapper
{
    public static EmitenteClipp Mapear(FbDataReader reader)
    {
        return new EmitenteClipp
        {
            Nome = ObterString(reader, "NOME"),
            NomeFantasia = ObterString(reader, "NOME_FANTA"),
            Cnpj = ObterString(reader, "CNPJ"),
            Endereco = ObterString(reader, "ENDERECO"),
            Cidade = ObterString(reader, "CIDADE")
        };
    }

    private static string ObterString(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }
}
