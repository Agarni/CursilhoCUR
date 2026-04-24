using MCC_CUR_NET9.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MCC_CUR_NET9.Reports;

public class QuartosReport : BaseQuestPDFReport
{
    public QuartosReport(List<Candidato> candidatos) : base(candidatos)
    {
    }

    public override byte[] GeneratePDF()
    {
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho;

        var candidatosPorQuarto = _candidatos
            .OrderBy(c => c.NumeroQuarto)
            .ThenBy(c => c.Nome)
            .GroupBy(c => string.IsNullOrWhiteSpace(c.NumeroQuarto) ? "Sem quarto" : c.NumeroQuarto!.Trim())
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
                    if (!candidatosPorQuarto.Any())
                    {
                        column.Item().PaddingTop(20).AlignCenter().Text("Nenhum cursilhista encontrado.")
                            .FontSize(12).FontColor(Colors.Grey.Darken1);
                        return;
                    }

                    foreach (var grupo in candidatosPorQuarto)
                    {
                        column.Item().PaddingTop(8).Column(section =>
                        {
                            section.Item().Text($"Quarto: {grupo.Key}")
                                .FontSize(12).Bold().FontColor(Colors.Blue.Darken2);

                            section.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(4);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("NOME").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("CIDADE").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("GRUPO").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(4).Text("TELEFONE").FontSize(9).Bold();
                                });

                                foreach (var candidato in grupo)
                                {
                                    var nomeExibicao = string.IsNullOrWhiteSpace(candidato.NomeCracha)
                                        ? candidato.Nome
                                        : $"{candidato.Nome} ({candidato.NomeCracha})";

                                    table.Cell().Border(1).Padding(4).Text(nomeExibicao).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(candidato.CandidatoCidade?.NomeCidade ?? string.Empty).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(candidato.Grupo?.Nome ?? string.Empty).FontSize(9);
                                    table.Cell().Border(1).Padding(4).Text(candidato.Telefones ?? string.Empty).FontSize(9);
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
}

