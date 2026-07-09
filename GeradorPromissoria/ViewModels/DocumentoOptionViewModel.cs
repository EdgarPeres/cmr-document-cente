namespace GeradorPromissoria.ViewModels;

public sealed class DocumentoOptionViewModel
{
    public DocumentoOptionViewModel(string id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public string Id { get; }
    public string Nome { get; }
}
