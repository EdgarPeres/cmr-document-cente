using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Interfaces;
using GeradorPromissoria.ClippIntegration.Mappers;
using GeradorPromissoria.ClippIntegration.Models;
using GeradorPromissoria.ClippIntegration.Queries;
using GeradorPromissoria.ClippIntegration.Services;
using System.Globalization;

namespace GeradorPromissoria.ClippIntegration.Repositories;

internal sealed class PedidoRepository : IPedidoRepository
{
    private readonly IClippConnectionFactory _connectionFactory;
    private readonly ClippConnectionSettings _settings;

    public PedidoRepository(IClippConnectionFactory connectionFactory, ClippConnectionSettings settings)
    {
        _connectionFactory = connectionFactory;
        _settings = settings;
    }

    public async Task<IReadOnlyList<PedidoRecente>> ObterRecentesAsync(int quantidade, CancellationToken cancellationToken)
    {
        if (_settings.UsesRemoteServer)
        {
            return await ExecutarConsultaNativaAsync(PedidoQueries.ObterPedidosRecentes, cancellationToken);
        }

        await using var connection = _connectionFactory.Criar(_settings);
        await connection.OpenAsync(cancellationToken);

        return await ExecutarConsultaAsync(connection, PedidoQueries.ObterPedidosRecentes, cancellationToken);
    }

    public async Task<IReadOnlyList<PedidoRecente>> ConsultarAsync(string termo, int quantidade, CancellationToken cancellationToken)
    {
        if (_settings.UsesRemoteServer)
        {
            var sql = PedidoQueries.ConsultarPedidos.Replace(
                "@Termo",
                NativeFirebirdClient.SqlString(termo.Trim()),
                StringComparison.Ordinal);
            return await ExecutarConsultaNativaAsync(sql, cancellationToken);
        }

        await using var connection = _connectionFactory.Criar(_settings);
        await connection.OpenAsync(cancellationToken);

        await using var command = new FbCommand(PedidoQueries.ConsultarPedidos, connection);
        command.Parameters.Add("@Termo", FbDbType.VarChar).Value = termo.Trim();
        return await ExecutarCommandAsync(command, cancellationToken);
    }

    private async Task<IReadOnlyList<PedidoRecente>> ExecutarConsultaNativaAsync(
        string sql,
        CancellationToken cancellationToken)
    {
        var client = new NativeFirebirdClient(_settings);
        var rows = await client.QueryAsync(sql, cancellationToken);
        var pedidos = new List<PedidoRecente>();

        foreach (var row in rows)
        {
            var id = NativeFirebirdClient.Int32(row, "ID");
            var valorTotal = NativeFirebirdClient.Decimal(row, "VALOR_TOTAL");
            var parcelas = new List<PedidoParcela>();

            if (NativeFirebirdClient.Int32(row, "QTD_PARCELAS") > 0)
            {
                var parcelasSql = PedidoQueries.ObterParcelasPorPedido.Replace(
                    "@IdPedido",
                    id.ToString(CultureInfo.InvariantCulture),
                    StringComparison.Ordinal);
                var parcelasRows = await client.QueryAsync(parcelasSql, cancellationToken);
                parcelas = parcelasRows.Select(parcela => new PedidoParcela
                {
                    Sequencia = NativeFirebirdClient.Int32(parcela, "SEQUENCIA"),
                    Valor = NativeFirebirdClient.Decimal(parcela, "VALOR"),
                    DataVencimento = NativeFirebirdClient.DateTime(parcela, "DT_VENCTO")
                }).ToList();
            }

            if (parcelas.Count == 0)
            {
                parcelas = MontarParcelasPorPlano(
                    valorTotal,
                    row,
                    row => NativeFirebirdClient.Int32(row, "N_PARCELAS"),
                    row => NativeFirebirdClient.Int32(row, "INTERVALO"),
                    row => NativeFirebirdClient.Value(row, "INTERVALO_VAR"),
                    row => NativeFirebirdClient.Value(row, "ENTRADA"),
                    row => NativeFirebirdClient.DateTime(row, "DT_PEDIDO"),
                    row => NativeFirebirdClient.DateTime(row, "DT_VALIDA"));
            }

            pedidos.Add(new PedidoRecente
            {
                Id = id,
                Numero = NativeFirebirdClient.Value(row, "NUMERO"),
                Cliente = NativeFirebirdClient.Value(row, "CLIENTE"),
                CpfCnpj = NativeFirebirdClient.Value(row, "CPF_CNPJ"),
                Rg = NativeFirebirdClient.Value(row, "RG"),
                Endereco = NativeFirebirdClient.Value(row, "ENDERECO"),
                ValorTotal = valorTotal,
                QuantidadeParcelasDetalhadas = NativeFirebirdClient.Int32(row, "QTD_PARCELAS"),
                NumeroParcelasPlano = NativeFirebirdClient.Int32(row, "N_PARCELAS"),
                IntervaloParcelas = NativeFirebirdClient.Int32(row, "INTERVALO"),
                IntervaloVariavelParcelas = NativeFirebirdClient.Value(row, "INTERVALO_VAR"),
                EntradaParcelamento = NativeFirebirdClient.Value(row, "ENTRADA"),
                DataPedido = NativeFirebirdClient.DateTime(row, "DT_PEDIDO"),
                DataValidade = NativeFirebirdClient.DateTime(row, "DT_VALIDA"),
                Parcelas = parcelas
            });
        }

        return pedidos;
    }

    private static async Task<IReadOnlyList<PedidoRecente>> ExecutarConsultaAsync(
        FbConnection connection,
        string sql,
        CancellationToken cancellationToken)
    {
        await using var command = new FbCommand(sql, connection);
        return await ExecutarCommandAsync(command, cancellationToken);
    }

    private static async Task<IReadOnlyList<PedidoRecente>> ExecutarCommandAsync(
        FbCommand command,
        CancellationToken cancellationToken)
    {
        var pedidos = new List<PedidoRecente>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                pedidos.Add(PedidoMapper.Mapear(reader));
            }
        }

        var pedidosComParcelas = new List<PedidoRecente>();

        foreach (var pedido in pedidos)
        {
            pedidosComParcelas.Add(new PedidoRecente
            {
                Id = pedido.Id,
                Numero = pedido.Numero,
                Cliente = pedido.Cliente,
                CpfCnpj = pedido.CpfCnpj,
                Rg = pedido.Rg,
                Endereco = pedido.Endereco,
                ValorTotal = pedido.ValorTotal,
                QuantidadeParcelasDetalhadas = pedido.QuantidadeParcelasDetalhadas,
                NumeroParcelasPlano = pedido.NumeroParcelasPlano,
                IntervaloParcelas = pedido.IntervaloParcelas,
                IntervaloVariavelParcelas = pedido.IntervaloVariavelParcelas,
                EntradaParcelamento = pedido.EntradaParcelamento,
                DataPedido = pedido.DataPedido,
                DataValidade = pedido.DataValidade,
                Parcelas = await ObterParcelasAsync(command.Connection!, pedido, cancellationToken)
            });
        }

        return pedidosComParcelas;
    }

    private static async Task<IReadOnlyList<PedidoParcela>> ObterParcelasAsync(
        FbConnection connection,
        PedidoRecente pedido,
        CancellationToken cancellationToken)
    {
        var parcelas = new List<PedidoParcela>();

        if (pedido.QuantidadeParcelasDetalhadas <= 0)
        {
            return MontarParcelasPorPlano(pedido.ValorTotal, pedido);
        }

        await using var command = new FbCommand(PedidoQueries.ObterParcelasPorPedido, connection);
        command.Parameters.Add("@IdPedido", FbDbType.Integer).Value = pedido.Id;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            parcelas.Add(PedidoMapper.MapearParcela(reader));
        }

        if (parcelas.Count == 0)
        {
            return MontarParcelasPorPlano(pedido.ValorTotal, pedido);
        }

        return parcelas;
    }

    private static List<PedidoParcela> MontarParcelasPorPlano(decimal valorTotal, PedidoRecente pedido)
    {
        return MontarParcelasPorPlano(
            valorTotal,
            pedido,
            row => row.NumeroParcelasPlano,
            row => row.IntervaloParcelas,
            row => row.IntervaloVariavelParcelas,
            row => row.EntradaParcelamento,
            row => row.DataPedido,
            row => row.DataValidade);
    }

    private static async Task<IReadOnlyList<PedidoParcela>> ObterParcelasPorPlanoAsync(
        FbConnection connection,
        int idPedido,
        decimal valorTotal,
        CancellationToken cancellationToken)
    {
        await using var command = new FbCommand(PedidoQueries.ObterPlanoParcelamentoPorPedido, connection);
        command.Parameters.Add("@IdPedido", FbDbType.Integer).Value = idPedido;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return [];
        }

        return MontarParcelasPorPlano(
            valorTotal,
            reader,
            row => ObterInt32(row, "N_PARCELAS"),
            row => ObterInt32(row, "INTERVALO"),
            row => ObterString(row, "INTERVALO_VAR"),
            row => ObterString(row, "ENTRADA"),
            row => ObterDateTime(row, "DT_PEDIDO"),
            row => ObterDateTime(row, "DT_VALIDA"));
    }

    private static List<PedidoParcela> MontarParcelasPorPlano<T>(
        decimal valorTotal,
        T? row,
        Func<T, int> obterNumeroParcelas,
        Func<T, int> obterIntervalo,
        Func<T, string> obterIntervaloVariavel,
        Func<T, string> obterEntrada,
        Func<T, DateTime> obterDataPedido,
        Func<T, DateTime> obterDataValida)
        where T : class
    {
        if (row is null || valorTotal <= 0)
        {
            return [];
        }

        var numeroParcelas = Math.Max(1, obterNumeroParcelas(row));
        var valorBase = Math.Round(valorTotal / numeroParcelas, 2, MidpointRounding.AwayFromZero);
        var parcelas = new List<PedidoParcela>(numeroParcelas);
        var intervalos = ObterIntervalos(obterIntervaloVariavel(row), obterIntervalo(row), numeroParcelas);
        var dataPedido = obterDataPedido(row).Date;
        var dataVencimento = dataPedido;
        var temEntrada = string.Equals(obterEntrada(row).Trim(), "S", StringComparison.OrdinalIgnoreCase);

        for (var indice = 1; indice <= numeroParcelas; indice++)
        {
            if (indice == 1 && temEntrada)
            {
                dataVencimento = dataPedido;
            }
            else
            {
                dataVencimento = dataVencimento.AddDays(intervalos[indice - 1]);
            }

            var valorParcela = indice == numeroParcelas
                ? valorTotal - parcelas.Sum(parcela => parcela.Valor)
                : valorBase;

            parcelas.Add(new PedidoParcela
            {
                Sequencia = indice,
                Valor = valorParcela,
                DataVencimento = dataVencimento
            });
        }

        if (parcelas.Count == 1 && parcelas[0].DataVencimento == dataPedido)
        {
            parcelas[0] = new PedidoParcela
            {
                Sequencia = 1,
                Valor = parcelas[0].Valor,
                DataVencimento = obterDataValida(row).Date
            };
        }

        return parcelas;
    }

    private static IReadOnlyList<int> ObterIntervalos(string intervaloVariavel, int intervaloPadrao, int numeroParcelas)
    {
        var intervalos = intervaloVariavel
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(valor => int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dias) ? dias : 0)
            .Where(dias => dias > 0)
            .ToList();

        if (intervalos.Count == 0)
        {
            intervalos.Add(intervaloPadrao > 0 ? intervaloPadrao : 30);
        }

        while (intervalos.Count < numeroParcelas)
        {
            intervalos.Add(intervalos[^1]);
        }

        return intervalos;
    }

    private static string ObterString(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    private static int ObterInt32(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal), CultureInfo.InvariantCulture);
    }

    private static DateTime ObterDateTime(FbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? DateTime.Today : Convert.ToDateTime(reader.GetValue(ordinal), CultureInfo.InvariantCulture);
    }
}
