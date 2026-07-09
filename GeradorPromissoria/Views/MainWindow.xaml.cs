using System.Windows;
using GeradorPromissoria.ClippIntegration.Services;
using GeradorPromissoria.Services;
using GeradorPromissoria.Templates;
using GeradorPromissoria.ViewModels;

namespace GeradorPromissoria.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var viewModel = new MainViewModel(
            new PdfService(new NotaPromissoriaTemplate(), new ReciboTemplate()),
            new ValorPorExtensoService(),
            new DialogService(),
            new ClippImportService());

        DataContext = viewModel;
        Loaded += async (_, _) => await viewModel.InicializarAsync();
    }
}
