namespace GeradorPromissoria.Models;

public sealed class ReciboModel
{
    public string RecebemosDe { get; init; } = string.Empty;
    public string CpfCnpj { get; init; } = string.Empty;
    public decimal Valor { get; init; }
    public string ValorExtenso { get; init; } = string.Empty;
    public string ReferenteA { get; init; } = string.Empty;
    public string Local { get; init; } = string.Empty;
    public DateTime Data { get; init; }
    public string Observacoes { get; init; } = string.Empty;
    public string Emitente { get; init; } = string.Empty;
    public string NumeroPedido { get; init; } = string.Empty;
    public int NumeroParcela { get; init; }
}
