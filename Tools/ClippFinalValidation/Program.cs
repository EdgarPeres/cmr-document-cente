using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Services;

if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Informe o caminho da base Clipp como primeiro argumento.");
    Environment.ExitCode = 2;
    return;
}

var hostArg = args.Length >= 4 ? args[3] : string.Empty;
var portArg = args.Length >= 5 ? args[4] : string.Empty;
var iniPath = Path.Combine(AppContext.BaseDirectory, "cmr.ini");
await File.WriteAllTextAsync(
    iniPath,
    string.IsNullOrWhiteSpace(hostArg)
        ? $"[FB]{Environment.NewLine}Database={args[0]}{Environment.NewLine}"
        : $"[FB]{Environment.NewLine}Host={hostArg}{Environment.NewLine}Port={portArg}{Environment.NewLine}Database={args[0]}{Environment.NewLine}");

var mode = args.Length >= 2 ? args[1] : "auto";
var wireCrypt = args.Length >= 3 && Enum.TryParse<FbWireCrypt>(args[2], ignoreCase: true, out var parsedWireCrypt)
    ? parsedWireCrypt
    : (FbWireCrypt?)null;
Console.WriteLine($"BaseDirectory: {AppContext.BaseDirectory}");
Console.WriteLine($"Database: {args[0]}");
Console.WriteLine($"Host: {hostArg}");
Console.WriteLine($"Port: {portArg}");
Console.WriteLine($"Mode: {mode}");
Console.WriteLine($"FbServerTypes: {string.Join(", ", Enum.GetNames<FbServerType>())}");
Console.WriteLine($"ConnectionProperties: {string.Join(", ", typeof(FbConnectionStringBuilder).GetProperties().Select(property => property.Name).OrderBy(name => name))}");

await ValidarConexaoDiretaAsync(args[0], mode, wireCrypt, hostArg, portArg);

var service = new ClippImportService();
var emitente = await service.ObterEmitenteAsync();
var pedidos = await service.ObterPedidosRecentesAsync();

Console.WriteLine($"Emitente: {(emitente is null ? "(nao encontrado)" : emitente.Nome)}");
Console.WriteLine($"Cidade: {(emitente is null ? "(nao encontrada)" : emitente.Cidade)}");
Console.WriteLine($"PedidosRecentes: {pedidos.Count}");

foreach (var pedido in pedidos.Take(3))
{
    Console.WriteLine($"Pedido {pedido.Numero} | {pedido.Cliente} | {pedido.ValorTotal:N2} | Parcelas={pedido.Parcelas.Count}");
}

static async Task ValidarConexaoDiretaAsync(
    string database,
    string mode,
    FbWireCrypt? configuredWireCrypt,
    string configuredHost,
    string configuredPort)
{
    var serverType = mode.Equals("managed-remote", StringComparison.OrdinalIgnoreCase)
        ? FbServerType.Default
        : FbServerType.Embedded;
    var dataSource = "localhost";
    var databasePath = database;
    var port = 3050;

    if (serverType == FbServerType.Embedded)
    {
        if (!string.IsNullOrWhiteSpace(configuredHost))
        {
            dataSource = configuredHost;
            port = int.TryParse(configuredPort, out var parsedPort) ? parsedPort : 3052;
        }
        else
        {
            var separatorIndex = database.IndexOf(':');

            if (separatorIndex > 0 && !(separatorIndex == 1 && char.IsLetter(database[0])))
            {
                var hostPart = database[..separatorIndex];
                var portSeparatorIndex = hostPart.IndexOf('/');

                dataSource = portSeparatorIndex > 0 ? hostPart[..portSeparatorIndex] : hostPart;
                port = portSeparatorIndex > 0
                    && int.TryParse(hostPart[(portSeparatorIndex + 1)..], out var parsedPort)
                        ? parsedPort
                        : 3050;
                databasePath = $"inet://{dataSource}:{port}/{database[(separatorIndex + 1)..]}";
            }
        }
    }
    else
    {
        if (database.StartsWith(@"\\", StringComparison.Ordinal))
        {
            var uncParts = database.TrimStart('\\').Split('\\', 3);
            dataSource = uncParts[0];
            port = 3052;
            databasePath = Path.GetFileNameWithoutExtension(database);
        }
        else
        {
            var separatorIndex = database.IndexOf(':');

            if (separatorIndex > 0)
            {
                var hostPart = database[..separatorIndex];
                databasePath = database[(separatorIndex + 1)..];
                var portSeparatorIndex = hostPart.IndexOf('/');

                if (portSeparatorIndex > 0)
                {
                    dataSource = hostPart[..portSeparatorIndex];
                    _ = int.TryParse(hostPart[(portSeparatorIndex + 1)..], out port);
                }
                else
                {
                    dataSource = hostPart;
                }
            }
        }
    }

    var builder = new FbConnectionStringBuilder
    {
        Database = databasePath,
        DataSource = dataSource,
        Port = port,
        UserID = "SYSDBA",
        Password = "masterkey",
        Charset = "ISO8859_1",
        Dialect = 3,
        ServerType = serverType,
        ConnectionTimeout = 3,
        Pooling = false,
        WireCrypt = configuredWireCrypt ?? (serverType == FbServerType.Embedded ? FbWireCrypt.Enabled : FbWireCrypt.Disabled),
        ClientLibrary = Path.Combine(AppContext.BaseDirectory, "FirebirdServico", "fbclient.dll")
    };

    await using var connection = new FbConnection(builder.ConnectionString);
    await connection.OpenAsync();

    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT COUNT(*) FROM TB_PEDIDO_VENDA";
    var count = await command.ExecuteScalarAsync();

    Console.WriteLine($"ConexaoDireta: OK");
    Console.WriteLine($"TB_PEDIDO_VENDA: {count}");
}
