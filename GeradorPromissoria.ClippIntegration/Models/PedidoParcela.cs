namespace GeradorPromissoria.ClippIntegration.Models;

public sealed class PedidoParcela
{
    public int Sequencia { get; init; }
    public decimal Valor { get; init; }
    public DateTime DataVencimento { get; init; }
}
