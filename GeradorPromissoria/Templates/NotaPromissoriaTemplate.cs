using System.Globalization;
using System.IO;
using GeradorPromissoria.Helpers;
using GeradorPromissoria.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GeradorPromissoria.Templates;

public sealed class NotaPromissoriaTemplate : IPromissoriaTemplate
{
    private static readonly string CaminhoSelo = Path.Combine(
        AppContext.BaseDirectory,
        "Assets",
        "SELO_PROMISSORIA.png");
    private const int PromissoriasPorPagina = 3;
    private const float MargemPagina = 18;
    private const float EspacoEntreNotas = 8;
    private const float PaddingMoldura = 8;
    private const float Borda = 1;
    private const float LarguraSelo = 58;
    private const float PaddingConteudo = 10;
    private const float AlturaCabecalho = 25;
    private const float FontePadrao = 8.5f;
    private const float FontePequena = 7.5f;
    private const float FonteTitulo = 11.5f;
    private const float EspacoCorpo = 6;
    private static readonly CultureInfo CulturaBrasil = CultureInfo.GetCultureInfo("pt-BR");

    public IDocument Gerar(PromissoriaModel model)
    {
        return Gerar([model]);
    }

    public IDocument Gerar(IReadOnlyList<PromissoriaModel> models)
    {
        return Document.Create(container =>
        {
            foreach (var grupo in models.Chunk(PromissoriasPorPagina))
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(MargemPagina);
                    page.DefaultTextStyle(text => text.FontSize(FontePadrao).FontFamily("Arial").FontColor(Colors.Black));

                    page.Content().Column(column =>
                    {
                        column.Spacing(EspacoEntreNotas);

                        foreach (var model in grupo)
                        {
                            column.Item()
                                .ShowEntire()
                                .Border(Borda)
                                .BorderColor(Colors.Black)
                                .Padding(PaddingMoldura)
                                .Border(Borda)
                                .BorderColor(Colors.Grey.Darken1)
                                .Row(row =>
                                {
                                    row.ConstantItem(LarguraSelo).Element(DesenharSelo);
                                    row.RelativeItem().Element(content => DesenharNota(content, model));
                                });
                        }
                    });
                });
            }
        });
    }

    private static void DesenharSelo(IContainer container)
    {
        container
            .PaddingRight(8)
            .AlignCenter()
            .AlignMiddle()
            .Element(content =>
            {
                if (File.Exists(CaminhoSelo))
                {
                    content.Image(CaminhoSelo).FitArea();
                    return;
                }

                content
                    .Border(Borda)
                    .BorderColor(Colors.Black)
                    .AlignCenter()
                    .AlignMiddle()
                    .Text("SELO")
                    .Bold()
                    .FontSize(FonteTitulo);
            });
    }

    private static void DesenharNota(IContainer container, PromissoriaModel model)
    {
        container.Column(column =>
        {
            column.Spacing(EspacoCorpo);
            column.Item().Element(content => DesenharCabecalho(content, model));
            column.Item().PaddingHorizontal(PaddingConteudo).Element(content => DesenharCorpo(content, model));
        });
    }

    private static void DesenharCabecalho(IContainer container, PromissoriaModel model)
    {
        container
            .Height(AlturaCabecalho)
            .Background(Colors.Grey.Lighten3)
            .PaddingHorizontal(12)
            .Row(row =>
            {
                row.RelativeItem().AlignMiddle().Text(text =>
                {
                    text.Span("Numero: ").Bold();
                    text.Span(model.Numero);
                });

                row.RelativeItem().AlignCenter().AlignMiddle().Text("NOTA PROMISSORIA").FontSize(FonteTitulo).Bold();

                row.RelativeItem().AlignRight().AlignMiddle().Text(text =>
                {
                    text.Span("Vencimento: ").Bold();
                    text.Span(model.DataVencimento.ToString("dd/MM/yyyy"));
                });
            });
    }

    private static void DesenharCorpo(IContainer container, PromissoriaModel model)
    {
        container.Column(column =>
        {
            column.Spacing(EspacoCorpo);

            column.Item().Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span("Aos ");
                    text.Span($"{model.DataVencimento:dd} dias do mes de {model.DataVencimento.ToString("MMMM", CulturaBrasil)} de {model.DataVencimento:yyyy}");
                });

                row.ConstantItem(120).AlignRight().Text(text =>
                {
                    text.Span("Valor: ").Bold();
                    text.Span(model.Valor.ToString("C", CulturaBrasil));
                });
            });

            column.Item().Text(text =>
            {
                text.Span("Pagaremos por esta unica via de NOTA PROMISSORIA a ");
                text.Span(TextoOuTraco(model.Emitente)).Bold();
            });

            column.Item().Row(row =>
            {
                row.RelativeItem()
                    .BorderBottom(Borda)
                    .BorderColor(Colors.Black)
                    .PaddingBottom(2)
                    .Text(TextoOuTraco(model.ValorExtenso).ToUpperInvariant());

                row.ConstantItem(145).AlignRight().Text(text =>
                {
                    text.Span("CPF/CNPJ: ").Bold();
                    text.Span(TextoOuTraco(CpfHelper.Formatar(model.CPF)));
                });
            });

            column.Item().AlignRight().Text("em moeda corrente deste pais.").FontSize(FontePequena);

            column.Item().Row(row =>
            {
                row.RelativeItem().Column(left =>
                {
                    left.Spacing(4);
                    CampoLinha(left, "Pagavel em: ", TextoOuTraco(model.LocalPagamento));
                    CampoLinha(left, "Emitente: ", TextoOuTraco(model.NomeDevedor));
                    CampoLinha(left, "CPF/CNPJ: ", TextoOuTraco(CpfHelper.Formatar(model.CPF)));
                    CampoLinha(left, "Endereco: ", TextoOuTraco(model.Endereco));
                    CampoLinha(left, "Observacoes: ", TextoOuTraco(model.Observacoes));
                });

                row.ConstantItem(145).Column(right =>
                {
                    right.Spacing(22);
                    right.Item().Text(text =>
                    {
                        text.Span("Data da emissao: ").Bold();
                        text.Span(model.DataEmissao.ToString("dd/MM/yyyy"));
                    });

                    right.Item()
                        .PaddingRight(8)
                        .LineHorizontal(Borda);

                    right.Item().AlignCenter().Text("Assinatura").FontSize(FontePequena);
                });
            });
        });
    }

    private static void CampoLinha(ColumnDescriptor column, string rotulo, string valor)
    {
        column.Item().Text(text =>
        {
            text.Span(rotulo).Bold();
            text.Span(valor);
        });
    }

    private static string TextoOuTraco(string valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? "-" : valor.Trim();
    }
}
