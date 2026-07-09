using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Interfaces;

internal interface IClippConfigurationService
{
    Task<ClippConnectionSettings?> CarregarAsync(CancellationToken cancellationToken);
}
