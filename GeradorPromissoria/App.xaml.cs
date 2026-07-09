using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace GeradorPromissoria;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        base.OnStartup(e);
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var details = ObterDetalhes(e.Exception);
        RegistrarErro(details);

        MessageBox.Show(
            $"A aplicacao encontrou um erro inesperado.\n\n{details}\n\n" +
            "Um diagnostico foi salvo em %LOCALAPPDATA%\\CMR Document Center\\error.log.",
            "Erro",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
    }

    private static string ObterDetalhes(Exception exception)
    {
        var messages = new List<string>();

        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (!string.IsNullOrWhiteSpace(current.Message) &&
                !messages.Contains(current.Message, StringComparer.Ordinal))
            {
                messages.Add(current.Message);
            }
        }

        return string.Join(Environment.NewLine, messages);
    }

    private static void RegistrarErro(string details)
    {
        try
        {
            var directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CMR Document Center");
            Directory.CreateDirectory(directory);
            File.AppendAllText(
                Path.Combine(directory, "error.log"),
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]{Environment.NewLine}{details}{Environment.NewLine}{Environment.NewLine}",
                Encoding.UTF8);
        }
        catch
        {
            // O registro de diagnostico nao pode ocultar a falha original.
        }
    }
}
