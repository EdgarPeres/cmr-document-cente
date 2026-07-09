using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Services;

internal sealed class NativeFirebirdClient
{
    private readonly ClippConnectionSettings _settings;

    public NativeFirebirdClient(ClippConnectionSettings settings)
    {
        _settings = settings;
    }

    public async Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> QueryAsync(
        string sql,
        CancellationToken cancellationToken)
    {
        if (!_settings.UsesRemoteServer)
        {
            throw new InvalidOperationException("O cliente nativo remoto nao pode ser usado para uma base local.");
        }

        var runtimeDirectory = Path.Combine(AppContext.BaseDirectory, "FirebirdServico");
        var isqlPath = Path.Combine(runtimeDirectory, "isql.exe");
        var clientPath = Path.Combine(runtimeDirectory, "fbclient.dll");

        if (!File.Exists(isqlPath) || !File.Exists(clientPath))
        {
            throw new FileNotFoundException(
                "O runtime nativo do Firebird nao foi encontrado na pasta FirebirdServico.");
        }

        var database = $"inet://{_settings.Host}:{_settings.Port}/{_settings.Database}";
        var startInfo = new ProcessStartInfo
        {
            FileName = isqlPath,
            WorkingDirectory = runtimeDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.Latin1,
            StandardErrorEncoding = Encoding.Latin1
        };
        startInfo.ArgumentList.Add("-q");
        startInfo.ArgumentList.Add("-ch");
        startInfo.ArgumentList.Add(_settings.Charset);
        startInfo.ArgumentList.Add(database);
        startInfo.Environment["ISC_USER"] = "SYSDBA";
        startInfo.Environment["ISC_PASSWORD"] = "masterkey";
        startInfo.Environment["FIREBIRD"] = runtimeDirectory;

        using var process = new Process { StartInfo = startInfo };
        process.Start();
        using var cancellationRegistration = cancellationToken.Register(() =>
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch (InvalidOperationException)
            {
                // O processo terminou entre a verificacao e o cancelamento.
            }
        });

        var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.StandardInput.WriteLineAsync("SET LIST ON;");
        await process.StandardInput.WriteLineAsync("SET HEADING OFF;");
        await process.StandardInput.WriteLineAsync(sql.Trim().TrimEnd(';') + ";");
        await process.StandardInput.WriteLineAsync("QUIT;");
        process.StandardInput.Close();

        await process.WaitForExitAsync(cancellationToken);
        var output = await outputTask;
        var error = await errorTask;

        if (process.ExitCode != 0 || ContemErroFirebird(error) || ContemErroFirebird(output))
        {
            var detail = string.IsNullOrWhiteSpace(error) ? output : error;
            throw new InvalidOperationException(
                $"Falha na conexao nativa com {_settings.Host}:{_settings.Port}.\n{detail.Trim()}");
        }

        return ParseListOutput(output);
    }

    public static string SqlString(string value) => $"'{value.Replace("'", "''")}'";

    public static int Int32(IReadOnlyDictionary<string, string> row, string name) =>
        int.TryParse(Value(row, name), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;

    public static decimal Decimal(IReadOnlyDictionary<string, string> row, string name) =>
        decimal.TryParse(Value(row, name), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    public static DateTime DateTime(IReadOnlyDictionary<string, string> row, string name) =>
        System.DateTime.TryParse(Value(row, name), CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
            ? value
            : System.DateTime.Today;

    public static string Value(IReadOnlyDictionary<string, string> row, string name) =>
        row.TryGetValue(name, out var value) && value != "<null>" ? value.Trim() : string.Empty;

    private static bool ContemErroFirebird(string value) =>
        value.Contains("Statement failed", StringComparison.OrdinalIgnoreCase) ||
        value.Contains("SQL error code", StringComparison.OrdinalIgnoreCase) ||
        value.Contains("Unable to complete network request", StringComparison.OrdinalIgnoreCase) ||
        value.Contains("Error while trying to open file", StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> ParseListOutput(string output)
    {
        var rows = new List<IReadOnlyDictionary<string, string>>();
        var current = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in output.Replace("\r\n", "\n").Split('\n'))
        {
            if (line.StartsWith("Database:", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("SQL>", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                if (current.Count > 0)
                {
                    rows.Add(current);
                    current = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                }
                continue;
            }

            var separator = line.IndexOf(' ');
            if (separator <= 0)
            {
                continue;
            }

            var name = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();
            if (name.Length > 0)
            {
                current[name] = value;
            }
        }

        if (current.Count > 0)
        {
            rows.Add(current);
        }

        return rows;
    }
}
