using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Interfaces;

internal interface IClippConnectionFactory
{
    FbConnection Criar(ClippConnectionSettings settings);
}
