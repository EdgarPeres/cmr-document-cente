namespace GeradorPromissoria.ClippIntegration.Models;

internal sealed class ClippConnectionSettings
{
    public string Database { get; init; } = string.Empty;
    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 3050;
    public string User { get; init; } = "SYSDBA";
    public string Password { get; init; } = "masterkey";
    public string Charset { get; init; } = "ISO8859_1";
    public string Role { get; init; } = string.Empty;
    public string ClientLibrary { get; init; } = string.Empty;
    public string WireCrypt { get; init; } = "Enabled";
    public string ServerType { get; init; } = "Default";
    public bool UsesRemoteServer { get; init; }
}
