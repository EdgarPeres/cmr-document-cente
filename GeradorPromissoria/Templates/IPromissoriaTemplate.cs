using GeradorPromissoria.Models;
using QuestPDF.Infrastructure;

namespace GeradorPromissoria.Templates;

public interface IPromissoriaTemplate
{
    IDocument Gerar(PromissoriaModel model);
    IDocument Gerar(IReadOnlyList<PromissoriaModel> models);
}
