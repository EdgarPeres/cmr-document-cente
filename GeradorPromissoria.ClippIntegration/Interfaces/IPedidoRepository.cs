using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ClippIntegration.Interfaces;

internal interface IPedidoRepository
{
    Task<IReadOnlyList<PedidoRecente>> ObterRecentesAsync(int quantidade, CancellationToken cancellationToken);
    Task<IReadOnlyList<PedidoRecente>> ConsultarAsync(string termo, int quantidade, CancellationToken cancellationToken);
}
