using CursilhoCUR.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CursilhoCUR.Reports;

public static class CapasPersonalizadasReport
{
    public static byte[] Responsaveis(Cursilho cursilho, IReadOnlyList<Responsavel> responsaveis, ConfiguracaoImpressao config)
    {
        return Document.Create(document =>
        {
            foreach (var responsavel in responsaveis)
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(16);
                    page.Header().Column(column =>
                    {
                        if (config.ImprimirCursilhoCapa)
                            column.Item().Height(30).AlignCenter().ScaleToFit().Text(cursilho.DescricaoCursilho).FontSize(21).Bold().FontColor(Colors.Orange.Darken3);
                        if (config.ImprimirPeriodoCapa)
                            column.Item().Height(25).PaddingBottom(8).AlignRight().ScaleToFit().Text($"{cursilho.DataInicioCUR:dd/MM/yyyy} a {cursilho.DataFimCUR:dd/MM/yyyy}").FontSize(12).Bold();
                    });
                    page.Content().Row(row =>
                        {
                            row.ConstantItem(38).Background("#F7D0BB").AlignCenter().AlignMiddle()
                                .RotateLayoutCounterclockwise().PaddingHorizontal(4).ScaleToFit().Text(text =>
                                {
                                    if (!string.IsNullOrWhiteSpace(responsavel.EquipeFuncional))
                                        text.Span(responsavel.EquipeFuncional.Trim().ToUpperInvariant()).FontColor(Colors.Red.Darken2);
                                    if (!string.IsNullOrWhiteSpace(responsavel.EquipeFuncional) && !string.IsNullOrWhiteSpace(responsavel.Funcao))
                                        text.Span(": ");
                                    if (!string.IsNullOrWhiteSpace(responsavel.Funcao))
                                        text.Span(responsavel.Funcao.Trim().ToUpperInvariant()).FontColor(Colors.Black);
                                    text.DefaultTextStyle(s => s.FontSize(20).Bold());
                                });
                            row.RelativeItem().Layers(layers =>
                            {
                                if (config.ImagemCapa is { Length: > 0 })
                                    layers.Layer().Image(config.ImagemCapa).FitArea();
                                else
                                {
                                    var logo = Helpers.Helpers.LoadLogoBytes();
                                    if (logo is { Length: > 0 })
                                        layers.Layer().AlignCenter().AlignMiddle().Width(100).Image(logo).FitArea();
                                }
                                layers.PrimaryLayer().Extend().AlignBottom().PaddingHorizontal(24).PaddingBottom(12)
                                    .Background(Colors.White).Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(8).Column(info =>
                                    {
                                        var nome = string.IsNullOrWhiteSpace(responsavel.NomeCracha) ? responsavel.Nome : responsavel.NomeCracha;
                                        info.Item().AlignCenter().Text(nome).FontSize(20).Bold();
                                        if (!string.IsNullOrWhiteSpace(responsavel.Cidade?.NomeCidade))
                                            info.Item().AlignCenter().Text(responsavel.Cidade.NomeCidade).FontSize(16).Bold().FontColor(Colors.Red.Darken2);
                                    });
                            });
                        });
                    page.Footer().Column(column =>
                    {
                        if (config.ImprimirTemaLemaCapa && !string.IsNullOrWhiteSpace(cursilho.TemaCursilho))
                            column.Item().Height(25).PaddingTop(5).AlignCenter().ScaleToFit().Text(cursilho.TemaCursilho).FontSize(12).Italic();
                        if (config.ImprimirTemaLemaCapa && !string.IsNullOrWhiteSpace(cursilho.LemaCursilho))
                            column.Item().Height(20).PaddingTop(3).AlignRight().ScaleToFit().Text(cursilho.LemaCursilho).FontSize(10).Italic();
                    });
                });
        }).GeneratePdf();
    }

    public static byte[] Quadrante(Cursilho cursilho, ConfiguracaoImpressao config)
    {
        var imagem = config.ImagemCapa ?? Helpers.Helpers.LoadLogoBytes();
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.Content().Column(column =>
            {
                column.Item().PaddingTop(50).AlignCenter().Height((float)config.AlturaImagemCapaMm, Unit.Millimetre).Element(c =>
                {
                    if (imagem is { Length: > 0 }) c.Image(imagem).FitArea();
                    else c.AlignCenter().AlignMiddle().Text("MCC").FontSize(30).Bold().FontColor(Colors.Blue.Darken2);
                });
                column.Item().PaddingTop(25).AlignCenter().Text(config.TextoCapa).FontSize(16).Bold().FontColor(Colors.Blue.Darken3);
                column.Item().PaddingTop(25).AlignCenter().Text(cursilho.DescricaoCursilho).FontSize(20).Bold();
                column.Item().PaddingTop(5).AlignCenter().Text($"{cursilho.DataInicioCUR:dd/MM/yyyy} a {cursilho.DataFimCUR:dd/MM/yyyy}").FontSize(11);
                column.Item().PaddingTop(70).BorderTop(2).BorderBottom(2).BorderColor(Colors.Blue.Darken2).Padding(20).AlignCenter().Text(config.TituloCapaQuadrante).FontSize(12).FontColor(Colors.Grey.Darken1);
            });
        })).GeneratePdf();
    }
}
