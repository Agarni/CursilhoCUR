using MCC_CUR_NET9.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MCC_CUR_NET9.Reports;

public class QuartosReport : BaseQuestPDFReport
{
    private readonly List<Responsavel> _responsaveis;

    public QuartosReport(List<Candidato> candidatos, List<Responsavel> responsaveis) : base(candidatos)
    {
        _responsaveis = responsaveis ?? new List<Responsavel>();
    }

    private record QuartoEntry(string Nome, string? NomeCracha, string? NomeCidade, string? GrupoNome, string? Telefones, string? NumeroQuarto, string Tipo);

    public override byte[] GeneratePDF()
    {
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho
            ?? _responsaveis.FirstOrDefault()?.Cursilho;

        var entries = new List<QuartoEntry>();

        foreach (var c in _candidatos)
        {
            entries.Add(new QuartoEntry(
                c.Nome,
                c.NomeCracha,
                c.CandidatoCidade?.NomeCidade,
                c.Grupo?.Nome,
                c.Telefones,
                c.NumeroQuarto,
                "Cursilhista"));
        }

        foreach (var r in _responsaveis)
        {
            var isRetaguarda = r.Equipe is Equipe.Retaguarda or Equipe.AuxiliarRetaguarda;
            if (isRetaguarda && string.IsNullOrWhiteSpace(r.NumeroQuarto))
                continue;

            entries.Add(new QuartoEntry(
                r.Nome,
                r.NomeCracha,
                r.Cidade?.NomeCidade,
                null,
                r.Telefones,
                r.NumeroQuarto,
                "Responsável"));
        }

        var quartos = entries
            .OrderBy(e => string.IsNullOrWhiteSpace(e.NumeroQuarto) ? 1 : 0)
            .ThenBy(e => ParseQuartoOrMax(e.NumeroQuarto))
            .ThenBy(e => e.NumeroQuarto)
            .ThenBy(e => e.Tipo)
            .ThenBy(e => e.Nome)
            .GroupBy(e => string.IsNullOrWhiteSpace(e.NumeroQuarto) ? "Sem quarto" : e.NumeroQuarto!.Trim())
            .ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);

                page.Header().Column(header =>
                {
                    ComposeReportHeaderMcc(header, cursilho);
                    header.Item().PaddingTop(4).AlignCenter().Text("Relatório de Quartos")
                        .FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                });

                page.Content().Column(column =>
                {
                    if (!quartos.Any())
                    {
                        column.Item().PaddingTop(20).AlignCenter().Text("Nenhum registro encontrado.")
                            .FontSize(12).FontColor(Colors.Grey.Darken1);
                        return;
                    }

                    foreach (var grupo in quartos)
                    {
                        column.Item().PaddingTop(8).Column(section =>
                        {
                            section.Item().Text($"Quarto: {grupo.Key}")
                                .FontSize(12).Bold().FontColor(Colors.Blue.Darken2);

                            section.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1.5f);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("NOME").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("CIDADE").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("GRUPO").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("TELEFONE").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("TIPO").FontSize(9).Bold();
                                });

                                foreach (var entry in grupo)
                                {
                                    var nomeExibicao = string.IsNullOrWhiteSpace(entry.NomeCracha)
                                        ? entry.Nome
                                        : $"{entry.Nome} ({entry.NomeCracha})";

                                    table.Cell().Border(1).Padding(4).Text(nomeExibicao).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(entry.NomeCidade ?? string.Empty).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(entry.GrupoNome ?? string.Empty).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(entry.Telefones ?? string.Empty).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(entry.Tipo).FontSize(9);
                                }
                            });

                            section.Item().AlignRight().PaddingTop(2).Text($"Total no quarto: {grupo.Count()}")
                                .FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                        });
                    }
                });

                page.Footer().Column(footer => { ComposeFooterMcc(footer); });
            });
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
