namespace GeradorPromissoria.Models;

public sealed class PromissoriaModel
{
    public string Numero { get; init; } = string.Empty;
    public string Emitente { get; init; } = string.Empty;
    public string CidadeEmitente { get; init; } = string.Empty;
    public string NomeDevedor { get; init; } = string.Empty;
    public string CPF { get; init; } = string.Empty;
    public string RG { get; init; } = string.Empty;
    public string Endereco { get; init; } = string.Empty;
    public decimal Valor { get; init; }
    public string ValorExtenso { get; init; } = string.Empty;
    public DateTime DataEmissao { get; init; }
    public DateTime DataVencimento { get; init; }
    public string LocalPagamento { get; init; } = string.Empty;
    public string Observacoes { get; init; } = string.Empty;
}
