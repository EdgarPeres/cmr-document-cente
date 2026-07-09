namespace GeradorPromissoria.ClippIntegration.Queries;

internal static class EmpresaQueries
{
    public const string ObterEmitente = """
        SELECT FIRST 1
            E.NOME,
            E.NOME_FANTA,
            E.CNPJ,
            CID.NOME AS CIDADE,
            TRIM(
                COALESCE(E.END_TIPO, '') || ' ' ||
                COALESCE(E.END_LOGRAD, '') || ', ' ||
                COALESCE(E.END_NUMERO, '') || ' ' ||
                COALESCE(E.END_COMPLE, '') || ' - ' ||
                COALESCE(E.END_BAIRRO, '')
            ) AS ENDERECO
        FROM TB_EMITENTE E
        LEFT JOIN TB_CIDADE_SIS CID ON CID.ID_CIDADE = E.ID_CIDADE
        """;
}
