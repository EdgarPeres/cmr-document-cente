using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace GeradorPromissoria.Services;

public sealed class DialogService : IDialogService
{
    public string? SelecionarCaminhoPdf(string nomeArquivoSugerido)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Salvar nota promissoria",
            FileName = nomeArquivoSugerido,
            DefaultExt = ".pdf",
            Filter = "Arquivo PDF (*.pdf)|*.pdf"
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public void ExibirInformacao(string mensagem, string titulo)
    {
        MessageBox.Show(mensagem, titulo, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void ExibirErro(string mensagem, string titulo)
    {
        MessageBox.Show(mensagem, titulo, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public bool Confirmar(string mensagem, string titulo)
    {
        return MessageBox.Show(mensagem, titulo, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    public void AbrirArquivo(string caminhoArquivo)
    {
        if (!File.Exists(caminhoArquivo))
        {
            ExibirErro("O arquivo gerado nao foi encontrado.", "Abrir PDF");
            return;
        }

        Process.Start(new ProcessStartInfo(caminhoArquivo) { UseShellExecute = true });
    }

    public void FecharAplicacao()
    {
        Application.Current.Shutdown();
    }
}
