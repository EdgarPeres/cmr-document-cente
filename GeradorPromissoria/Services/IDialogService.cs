namespace GeradorPromissoria.Services;

public interface IDialogService
{
    string? SelecionarCaminhoPdf(string nomeArquivoSugerido);
    void ExibirInformacao(string mensagem, string titulo);
    void ExibirErro(string mensagem, string titulo);
    bool Confirmar(string mensagem, string titulo);
    void AbrirArquivo(string caminhoArquivo);
    void FecharAplicacao();
}
