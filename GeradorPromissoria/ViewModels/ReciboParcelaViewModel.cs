using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using GeradorPromissoria.ClippIntegration.Models;

namespace GeradorPromissoria.ViewModels;

public sealed class ReciboParcelaViewModel : ObservableObject
{
    private bool _selecionada = true;

    public ReciboParcelaViewModel(PedidoParcela parcela, int indice)
    {
        Parcela = parcela;
        NumeroParcela = indice;
    }

    public PedidoParcela Parcela { get; }
    public int NumeroParcela { get; }
    public decimal Valor => Parcela.Valor;
    public DateTime DataVencimento => Parcela.DataVencimento;
    public string ValorFormatado => Valor.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));
    public string DataVencimentoFormatada => DataVencimento.ToString("dd/MM/yyyy");

    public bool Selecionada
    {
        get => _selecionada;
        set => SetProperty(ref _selecionada, value);
    }
}
