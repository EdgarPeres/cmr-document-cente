using System.IO;
using GeradorPromissoria.ClippIntegration.Interfaces;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Services;

internal sealed class ClippConfigurationService : IClippConfigurationService
{
    private const string IniFileName = "cmr.ini";
    private const int DefaultPort = 3050;
    private const int DefaultRemotePort = 3052;
    private const string DefaultUser = "SYSDBA";
    private const string DefaultPassword = "masterkey";
    private const string DefaultCharset = "ISO8859_1";
    private const string EmbeddedWireCrypt = "Enabled";
    private const string RemoteWireCrypt = "Disabled";
    private const string EmbeddedServerType = "Embedded";
    private const string NativeServerType = "Embedded";
    private static readonly string DefaultClientLibrary = Path.Combine(
        AppContext.BaseDirectory,
        "FirebirdServico",
        "fbclient.dll");

    private static readonly string DefaultIniContent = """
        ; =====================================================
        ; CMR Document Center
        ;
        ; Configuracao da integracao com o ERP Clipp.
        ;
        ; Banco local, aberto pelo Firebird Embedded:
        ; Database=C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
        ;
        ; Firebird 5 remoto, no mesmo formato utilizado pelo CLIPP.ini:
        ; Database=CMRSRV/3052:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
        ;
        ; Firebird 2.5 remoto (recomendado para bases criadas no Firebird 2.5):
        ; Database=SERVIDOR/3050:C:\Caminho\CLIPP.FDB
        ;
        ; Em conexoes remotas, o caminho deve ser o caminho local da base no
        ; servidor Firebird. Nao utilize caminho UNC ou compartilhamento Windows.
        ;
        ; O formato separado Host, Port e Database tambem continua aceito.
        ;
        ; Apos alterar este arquivo, reinicie a aplicacao.
        ; =====================================================

        [FB]
        Database=CMRSRV/3052:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
        """;

    private readonly string _iniPath;

    public ClippConfigurationService()
    {
        _iniPath = Path.Combine(AppContext.BaseDirectory, IniFileName);
    }

    public async Task<ClippConnectionSettings?> CarregarAsync(CancellationToken cancellationToken)
    {
        await GarantirArquivoIniAsync(cancellationToken);

        var values = await LerFbSectionAsync(cancellationToken);
        values.TryGetValue("Database", out var database);
        values.TryGetValue("Host", out var host);
        values.TryGetValue("Port", out var portText);

        if (string.IsNullOrWhiteSpace(database))
        {
            return null;
        }

        var normalizedDatabase = database.Trim();

        if (EhConexaoRemotaCompleta(normalizedDatabase))
        {
            return CriarConfiguracaoFinal(ParseDatabase(normalizedDatabase));
        }

        if (!string.IsNullOrWhiteSpace(host))
        {
            return CriarConfiguracaoFinal(ParseRemoteDatabase(
                normalizedDatabase,
                host.Trim(),
                portText?.Trim()));
        }

        var settings = ParseDatabase(normalizedDatabase);
        return CriarConfiguracaoFinal(settings);
    }

    private static ClippConnectionSettings CriarConfiguracaoFinal(ClippConnectionSettings settings)
    {
        var nativeClient = settings.ServerType.Equals(EmbeddedServerType, StringComparison.OrdinalIgnoreCase);

        return new ClippConnectionSettings
        {
            Database = settings.Database,
            Host = settings.Host,
            Port = settings.Port,
            User = DefaultUser,
            Password = DefaultPassword,
            Charset = DefaultCharset,
            Role = string.Empty,
            ClientLibrary = nativeClient ? DefaultClientLibrary : string.Empty,
            WireCrypt = settings.UsesRemoteServer ? RemoteWireCrypt : EmbeddedWireCrypt,
            ServerType = settings.ServerType,
            UsesRemoteServer = settings.UsesRemoteServer
        };
    }

    private async Task GarantirArquivoIniAsync(CancellationToken cancellationToken)
    {
        if (File.Exists(_iniPath))
        {
            return;
        }

        await File.WriteAllTextAsync(_iniPath, DefaultIniContent, cancellationToken);
    }

    private async Task<Dictionary<string, string>> LerFbSectionAsync(CancellationToken cancellationToken)
    {
        var inFbSection = false;
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var lines = await File.ReadAllLinesAsync(_iniPath, cancellationToken);

        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();

            if (trimmedLine.Length == 0 || trimmedLine.StartsWith(';'))
            {
                continue;
            }

            if (trimmedLine.StartsWith('[') && trimmedLine.EndsWith(']'))
            {
                inFbSection = trimmedLine.Equals("[FB]", StringComparison.OrdinalIgnoreCase);
                continue;
            }

            if (!inFbSection)
            {
                continue;
            }

            var separatorIndex = trimmedLine.IndexOf('=');

            if (separatorIndex < 0)
            {
                continue;
            }

            var key = trimmedLine[..separatorIndex].Trim();

            values[key] = trimmedLine[(separatorIndex + 1)..].Trim();
        }

        return values;
    }

    private static ClippConnectionSettings ParseDatabase(string database)
    {
        if (EhCaminhoLocal(database))
        {
            return new ClippConnectionSettings
            {
                Database = database,
                Host = "localhost",
                Port = DefaultPort,
                ServerType = EmbeddedServerType
            };
        }

        if (database.StartsWith(@"\\", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Para conectar a base Clipp em rede, informe Host, Port e Database no cmr.ini. Nao use caminho UNC.");
        }

        var hostSeparatorIndex = database.IndexOf(':');

        if (hostSeparatorIndex <= 0)
        {
            return new ClippConnectionSettings
            {
                Database = database,
                Host = "localhost",
                Port = DefaultPort,
                ServerType = EmbeddedServerType
            };
        }

        var hostPart = database[..hostSeparatorIndex].Trim();
        var databasePath = database[(hostSeparatorIndex + 1)..].Trim();
        var host = hostPart;
        var port = DefaultPort;
        var portSeparatorIndex = hostPart.IndexOf('/');

        if (portSeparatorIndex >= 0)
        {
            host = hostPart[..portSeparatorIndex].Trim();
            port = ParsePort(hostPart[(portSeparatorIndex + 1)..].Trim(), DefaultPort);
        }

        return new ClippConnectionSettings
        {
            Database = databasePath,
            Host = host,
            Port = port,
            ServerType = NativeServerType,
            UsesRemoteServer = true
        };
    }

    private static ClippConnectionSettings ParseRemoteDatabase(
        string database,
        string host,
        string? configuredPort)
    {
        if (database.StartsWith(@"\\", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Para conectar a base Clipp em rede, informe em Database o caminho local do servidor Firebird ou um alias. Nao use caminho UNC.");
        }

        var port = ParsePort(configuredPort, DefaultRemotePort);

        return new ClippConnectionSettings
        {
            Database = database,
            Host = host,
            Port = port,
            ServerType = NativeServerType,
            UsesRemoteServer = true
        };
    }

    private static int ParsePort(string? portText, int defaultPort)
    {
        return int.TryParse(portText, out var port) && port > 0
            ? port
            : defaultPort;
    }

    private static bool EhCaminhoLocal(string database)
    {
        return database.Length >= 3
            && char.IsLetter(database[0])
            && database[1] == ':'
            && (database[2] == '\\' || database[2] == '/');
    }

    private static bool EhConexaoRemotaCompleta(string database)
    {
        var separatorIndex = database.IndexOf(':');

        return separatorIndex > 0
            && !EhCaminhoLocal(database)
            && !database.StartsWith(@"\\", StringComparison.Ordinal);
    }
}
