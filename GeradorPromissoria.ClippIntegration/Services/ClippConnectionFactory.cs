using System.Net;
using System.Net.Sockets;
using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Interfaces;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Services;

internal sealed class ClippConnectionFactory : IClippConnectionFactory
{
    public FbConnection Criar(ClippConnectionSettings settings)
    {
        ValidarHostRemoto(settings);

        var builder = new FbConnectionStringBuilder
        {
            Database = settings.Database,
            DataSource = string.IsNullOrWhiteSpace(settings.Host) ? "localhost" : settings.Host,
            Port = settings.Port,
            UserID = settings.User,
            Password = settings.Password,
            Charset = settings.Charset,
            Dialect = 3,
            ServerType = ParseServerType(settings.ServerType),
            ConnectionTimeout = 3,
            Pooling = false,
            WireCrypt = ParseWireCrypt(settings.WireCrypt)
        };

        if (!string.IsNullOrWhiteSpace(settings.Role))
        {
            builder.Role = settings.Role;
        }

        if (!string.IsNullOrWhiteSpace(settings.ClientLibrary))
        {
            builder.ClientLibrary = settings.ClientLibrary;
        }

        return new FbConnection(builder.ConnectionString);
    }

    private static void ValidarHostRemoto(ClippConnectionSettings settings)
    {
        if (!settings.UsesRemoteServer)
        {
            return;
        }

        try
        {
            if (Dns.GetHostAddresses(settings.Host).Length == 0)
            {
                throw new SocketException((int)SocketError.HostNotFound);
            }
        }
        catch (SocketException ex)
        {
            throw new InvalidOperationException(
                $"O host Firebird '{settings.Host}' informado no cmr.ini nao foi encontrado.",
                ex);
        }
    }

    private static FbWireCrypt ParseWireCrypt(string value)
    {
        return Enum.TryParse<FbWireCrypt>(value, ignoreCase: true, out var wireCrypt)
            ? wireCrypt
            : FbWireCrypt.Enabled;
    }

    private static FbServerType ParseServerType(string value)
    {
        return Enum.TryParse<FbServerType>(value, ignoreCase: true, out var serverType)
            ? serverType
            : FbServerType.Default;
    }
}
