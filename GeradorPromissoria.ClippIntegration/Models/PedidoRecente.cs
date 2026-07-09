namespace GeradorPromissoria.ClippIntegration.Models;

public sealed class PedidoRecente
{
    public int Id { get; init; }
    public string Numero { get; init; } = string.Empty;
    public string Cliente { get; init; } = string.Empty;
    public string CpfCnpj { get; init; } = string.Empty;
    public string Rg { get; init; } = string.Empty;
    public string Endereco { get; init; } = string.Empty;
    public decimal ValorTotal { get; init; }
    public int QuantidadeParcelasDetalhadas { get; init; }
    public int NumeroParcelasPlano { get; init; }
    public int IntervaloParcelas { get; init; }
    public string IntervaloVariavelParcelas { get; init; } = string.Empty;
    public string EntradaParcelamento { get; init; } = string.Empty;
    public DateTime DataPedido { get; init; } = DateTime.Today;
    public DateTime DataValidade { get; init; } = DateTime.Today;
    public IReadOnlyList<PedidoParcela> Parcelas { get; init; } = [];
}
