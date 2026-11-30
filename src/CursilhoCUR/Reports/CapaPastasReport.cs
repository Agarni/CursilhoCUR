using CursilhoCUR.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CursilhoCUR.Reports;

public class CapaPastasReport : BaseQuestPDFReport
{
    private readonly string? _imagemPath;

    public CapaPastasReport(List<Candidato> candidatos, string? imagemPath = null) : base(candidatos)
        => _imagemPath = imagemPath;

    public override byte[] GeneratePDF()
    {
        var grupos = _candidatos.Where(c => c.Grupo != null && !c.Grupo.Nome.Contains('#'))
            .GroupBy(c => c.GrupoId).Select(g => g.First().Grupo).OrderBy(g => g.Nome).ToList();
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho;
        var logo = Helpers.Helpers.LoadLogoBytes();
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.Content().Column(column =>
            {
                if (grupos.Count == 0)
                    column.Item().AlignCenter().Text("Nenhum grupo encontrado para as capas.").FontSize(16);
                for (var i = 0; i < grupos.Count; i++)
                {
                    if (i > 0) column.Item().PageBreak();
                    var grupo = grupos[i];
                    column.Item().PaddingTop(60).AlignCenter().Height(90).Element(container =>
                    {
                        if (!string.IsNullOrEmpty(_imagemPath)) container.Image(_imagemPath).FitArea();
                        else if (logo is { Length: > 0 }) container.Image(logo).FitArea();
                        else container.AlignCenter().AlignMiddle().Text("MCC").FontSize(28).Bold().FontColor(Colors.Blue.Darken2);
                    });
                    column.Item().PaddingTop(25).AlignCenter().Text("MOVIMENTO DE CURSILHOS DE CRISTANDADE")
                        .FontSize(17).Bold().FontColor(Colors.Blue.Darken3);
                    if (cursilho != null)
                    {
                        column.Item().PaddingTop(22).AlignCenter().Text(cursilho.DescricaoCursilho).FontSize(18).Bold();
                        column.Item().PaddingTop(5).AlignCenter().Text(FormatPeriod(cursilho)).FontSize(11).FontColor(Colors.Grey.Darken1);
                        if (!string.IsNullOrWhiteSpace(cursilho.TemaCursilho))
                            column.Item().PaddingTop(12).AlignCenter().Text(cursilho.TemaCursilho).FontSize(11).Italic();
                    }
                    column.Item().PaddingTop(70).BorderTop(2).BorderBottom(2).BorderColor(Colors.Blue.Darken2)
                        .PaddingVertical(25).AlignCenter().Column(section =>
                        {
                            section.Item().AlignCenter().Text("GRUPO").FontSize(11).FontColor(Colors.Grey.Darken1);
                            section.Item().PaddingTop(8).AlignCenter().Text(grupo.Nome).FontSize(28).Bold().FontColor(Colors.Blue.Darken3);
                        });
                }
            });
        })).GeneratePdf();
    }
}
