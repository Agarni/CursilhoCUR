using MCC_CUR_NET9.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace MCC_CUR_NET9.Reports;

public class QuartosPorPaginaReport : BaseQuestPDFReport
{
    private readonly List<Responsavel> _responsaveis;

    public QuartosPorPaginaReport(List<Candidato> candidatos, List<Responsavel> responsaveis) : base(candidatos)
    {
        _responsaveis = responsaveis ?? new List<Responsavel>();
    }

    private record QuartoEntry(string Nome, string? NomeCidade, string? NumeroQuarto);

    public override byte[] GeneratePDF()
    {
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho
            ?? _responsaveis.FirstOrDefault()?.Cursilho;
        var logoBytes = MCC_CUR_NET9.Helpers.Helpers.LoadLogoBytes();

        var entries = new List<QuartoEntry>();

        foreach (var c in _candidatos)
        {
            if (!string.IsNullOrWhiteSpace(c.NumeroQuarto))
                entries.Add(new QuartoEntry(c.Nome, c.CandidatoCidade?.NomeCidade, c.NumeroQuarto!.Trim()));
        }

        foreach (var r in _responsaveis)
        {
            if (!string.IsNullOrWhiteSpace(r.NumeroQuarto))
                entries.Add(new QuartoEntry(r.Nome, r.Cidade?.NomeCidade, r.NumeroQuarto!.Trim()));
        }

        var quartos = entries
            .OrderBy(e => ParseQuartoOrMax(e.NumeroQuarto))
            .ThenBy(e => e.NumeroQuarto)
            .ThenBy(e => e.Nome)
            .GroupBy(e => e.NumeroQuarto!)
            .ToList();

        var document = Document.Create(container =>
        {
            if (!quartos.Any())
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);

                    page.Header().AlignCenter().Text("Nenhum registro com quarto definido.")
                        .FontSize(16).Bold().FontColor(Colors.Grey.Darken2);

                    page.Footer().AlignCenter().Text(cursilho?.DescricaoCursilho ?? "Cursilho não informado")
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                });

                return;
            }

            foreach (var grupo in quartos)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);

                    page.Header().Column(header =>
                    {
                        header.Item().Row(row =>
                        {
                            row.ConstantItem(120).Height(45).Element(logo =>
                            {
                                if (logoBytes is { Length: > 0 })
                                {
                                    logo.Image(logoBytes).FitHeight();
                                    return;
                                }

                                logo.AlignLeft().AlignMiddle().Text("MCC")
                                    .FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
                            });

                            row.RelativeItem().AlignCenter().AlignMiddle().Text($"QUARTO {grupo.Key}")
                                .FontSize(38).Bold().LetterSpacing(0.25f).FontColor(Colors.Grey.Darken4);

                            row.ConstantItem(120);
                        });

                        header.Item().PaddingTop(8).LineHorizontal(1.2f).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingTop(12).AlignMiddle().AlignCenter().Column(content =>
                    {
                        foreach (var entry in grupo.OrderBy(e => e.Nome))
                        {
                            var nome = string.IsNullOrWhiteSpace(entry.Nome)
                                ? "Sem nome"
                                : entry.Nome.Trim();

                            var cidade = string.IsNullOrWhiteSpace(entry.NomeCidade)
                                ? "Sem cidade"
                                : entry.NomeCidade!.Trim();

                            content.Item().AlignCenter().PaddingBottom(12).Text($"{nome} ({cidade})")
                                .FontSize(24).Bold().FontColor(Colors.Grey.Darken3);
                        }
                    });

                    page.Footer().Column(footer =>
                    {
                        footer.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        footer.Item().PaddingTop(6).AlignCenter().Text(cursilho?.DescricaoCursilho ?? "Cursilho não informado")
                            .FontSize(13).Bold().FontColor(Colors.Grey.Darken2);
                    });
                });
            }
        });

        return document.GeneratePdf();
    }

    private static int ParseQuartoOrMax(string? quarto)
    {
        return int.TryParse(quarto?.Trim(), out var numero)
            ? numero
            : int.MaxValue;
    }
}
