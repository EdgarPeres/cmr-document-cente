using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Interfaces;

public interface IClippImportService
{
    Task<IReadOnlyList<PedidoRecente>> ObterPedidosRecentesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PedidoRecente>> ConsultarPedidosAsync(string termo, CancellationToken cancellationToken = default);
    Task<EmitenteClipp?> ObterEmitenteAsync(CancellationToken cancellationToken = default);
}
