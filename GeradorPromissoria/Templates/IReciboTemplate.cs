using GeradorPromissoria.Models;
using QuestPDF.Infrastructure;

namespace GeradorPromissoria.Templates;

public interface IReciboTemplate
{
    IDocument Gerar(ReciboModel model);
    IDocument Gerar(IReadOnlyList<ReciboModel> models);
}
