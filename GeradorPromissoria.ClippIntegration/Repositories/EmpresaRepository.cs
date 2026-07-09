using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Interfaces;
using GeradorPromissoria.ClippIntegration.Mappers;
using GeradorPromissoria.ClippIntegration.Models;
using GeradorPromissoria.ClippIntegration.Queries;
using GeradorPromissoria.ClippIntegration.Services;

namespace GeradorPromissoria.ClippIntegration.Repositories;

internal sealed class EmpresaRepository : IEmpresaRepository
{
    private readonly IClippConnectionFactory _connectionFactory;
    private readonly ClippConnectionSettings _settings;

    public EmpresaRepository(IClippConnectionFactory connectionFactory, ClippConnectionSettings settings)
    {
        _connectionFactory = connectionFactory;
        _settings = settings;
    }

    public async Task<EmitenteClipp?> ObterEmitenteAsync(CancellationToken cancellationToken)
    {
        if (_settings.UsesRemoteServer)
        {
            var rows = await new NativeFirebirdClient(_settings)
                .QueryAsync(EmpresaQueries.ObterEmitente, cancellationToken);
            var row = rows.FirstOrDefault();
            return row is null
                ? null
                : new EmitenteClipp
                {
                    Nome = NativeFirebirdClient.Value(row, "NOME"),
                    NomeFantasia = NativeFirebirdClient.Value(row, "NOME_FANTA"),
                    Cnpj = NativeFirebirdClient.Value(row, "CNPJ"),
                    Endereco = NativeFirebirdClient.Value(row, "ENDERECO"),
                    Cidade = NativeFirebirdClient.Value(row, "CIDADE")
                };
        }

        await using var connection = _connectionFactory.Criar(_settings);
        await connection.OpenAsync(cancellationToken);

        await using var command = new FbCommand(EmpresaQueries.ObterEmitente, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken)
            ? EmpresaMapper.Mapear(reader)
            : null;
    }
}
