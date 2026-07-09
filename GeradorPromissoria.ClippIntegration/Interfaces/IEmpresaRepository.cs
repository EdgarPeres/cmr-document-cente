using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Interfaces;

internal interface IEmpresaRepository
{
    Task<EmitenteClipp?> ObterEmitenteAsync(CancellationToken cancellationToken);
}
