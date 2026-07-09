using GeradorPromissoria.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using GeradorPromissoria.Templates;

namespace GeradorPromissoria.Services;

public sealed class PdfService : IPdfService
{
    private readonly IPromissoriaTemplate _promissoriaTemplate;
    private readonly IReciboTemplate _reciboTemplate;

    public PdfService(IPromissoriaTemplate promissoriaTemplate, IReciboTemplate reciboTemplate)
    {
        _promissoriaTemplate = promissoriaTemplate;
        _reciboTemplate = reciboTemplate;
    }

    public void Gerar(PromissoriaModel promissoria, string caminhoArquivo)
    {
        Gerar([promissoria], caminhoArquivo);
    }

    public void Gerar(IReadOnlyList<PromissoriaModel> promissorias, string caminhoArquivo)
    {
        ConfigurarQuestPdf();
        _promissoriaTemplate.Gerar(promissorias).GeneratePdf(caminhoArquivo);
    }

    public void GerarRecibo(ReciboModel recibo, string caminhoArquivo)
    {
        GerarRecibos([recibo], caminhoArquivo);
    }

    public void GerarRecibos(IReadOnlyList<ReciboModel> recibos, string caminhoArquivo)
    {
        ConfigurarQuestPdf();
        _reciboTemplate.Gerar(recibos).GeneratePdf(caminhoArquivo);
    }

    private static void ConfigurarQuestPdf()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }
}
