using System.Globalization;
using GeradorPromissoria.Helpers;
using GeradorPromissoria.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GeradorPromissoria.Templates;

public sealed class ReciboTemplate : IReciboTemplate
{
    private const int RecibosPorPagina = 3;
    private const float MargemPagina = 18;
    private const float EspacoEntreRecibos = 8;
    private const float PaddingMoldura = 8;
    private const float Borda = 1;
    private const float AlturaCabecalho = 25;
    private const float FontePadrao = 8.5f;
    private const float FontePequena = 7.5f;
    private const float FonteTitulo = 11.5f;
    private const float EspacoCorpo = 6;
    private static readonly CultureInfo CulturaBrasil = CultureInfo.GetCultureInfo("pt-BR");

    public IDocument Gerar(ReciboModel model)
    {
        return Gerar([model]);
    }

    public IDocument Gerar(IReadOnlyList<ReciboModel> models)
    {
        return Document.Create(container =>
        {
            foreach (var grupo in models.Chunk(RecibosPorPagina))
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(MargemPagina);
                    page.DefaultTextStyle(text => text.FontSize(FontePadrao).FontFamily("Arial").FontColor(Colors.Black));

                    page.Content().Column(column =>
                    {
                        column.Spacing(EspacoEntreRecibos);

                        foreach (var model in grupo)
                        {
                            column.Item()
                                .ShowEntire()
                                .Border(Borda)
                                .BorderColor(Colors.Black)
                                .Padding(PaddingMoldura)
                                .Border(Borda)
                                .BorderColor(Colors.Grey.Darken1)
                                .Element(content => DesenharRecibo(content, model));
                        }
                    });
                });
            }
        });
    }

    private static void DesenharRecibo(IContainer container, ReciboModel model)
    {
        container.Column(column =>
        {
            column.Spacing(EspacoCorpo);
            column.Item().Element(content => DesenharCabecalho(content, model));
            column.Item().PaddingHorizontal(10).Element(content => DesenharCorpo(content, model));
        });
    }

    private static void DesenharCabecalho(IContainer container, ReciboModel model)
    {
        container
            .Height(AlturaCabecalho)
            .Background(Colors.Grey.Lighten3)
            .PaddingHorizontal(12)
            .Row(row =>
            {
                row.RelativeItem().AlignMiddle().Text(text =>
                {
                    text.Span("Pedido: ").Bold();
                    text.Span(TextoOuTraco(model.NumeroPedido));
                });

                row.RelativeItem().AlignCenter().AlignMiddle().Text("RECIBO").FontSize(FonteTitulo).Bold();

                row.RelativeItem().AlignRight().AlignMiddle().Text(text =>
                {
                    text.Span("Parcela: ").Bold();
                    text.Span(model.NumeroParcela.ToString("D2", CulturaBrasil));
                });
            });
    }

    private static void DesenharCorpo(IContainer container, ReciboModel model)
    {
        container.Column(column =>
        {
            column.Spacing(EspacoCorpo);

            column.Item().Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span("Recebemos de ");
                    text.Span(TextoOuTraco(model.RecebemosDe)).Bold();
                });

                row.ConstantItem(145).AlignRight().Text(text =>
                {
                    text.Span("Valor: ").Bold();
                    text.Span(model.Valor.ToString("C", CulturaBrasil));
                });
            });

            column.Item().Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span("CPF/CNPJ: ").Bold();
                    text.Span(TextoOuTraco(CpfHelper.Formatar(model.CpfCnpj)));
                });

                row.ConstantItem(145).AlignRight().Text(text =>
                {
                    text.Span("Data: ").Bold();
                    text.Span(model.Data.ToString("dd/MM/yyyy"));
                });
            });

            CampoLinha(column, "Valor por extenso: ", TextoOuTraco(model.ValorExtenso).ToUpperInvariant());
            CampoLinha(column, "Referente a: ", TextoOuTraco(model.ReferenteA));
            CampoLinha(column, "Observacoes: ", TextoOuTraco(model.Observacoes));

            column.Item().Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span("Local: ").Bold();
                    text.Span(TextoOuTraco(model.Local));
                });

                row.ConstantItem(170).Column(signature =>
                {
                    signature.Spacing(4);
                    signature.Item().PaddingTop(22).LineHorizontal(Borda);
                    signature.Item().AlignCenter().Text(TextoOuTraco(model.Emitente)).Bold().FontSize(FontePequena);
                    signature.Item().AlignCenter().Text("Recebedor").FontSize(FontePequena);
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
