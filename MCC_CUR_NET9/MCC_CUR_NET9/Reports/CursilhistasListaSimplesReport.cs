using MCC_CUR_NET9.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MCC_CUR_NET9.Reports;

public class CursilhistasListaSimplesReport : BaseQuestPDFReport
{
    private readonly bool _ordenarPorCidadeENome;

    public CursilhistasListaSimplesReport(List<Candidato> candidatos, bool ordenarPorCidadeENome = false)
        : base(candidatos)
    {
        _ordenarPorCidadeENome = ordenarPorCidadeENome;
    }

    public override byte[] GeneratePDF()
    {
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho;

        var candidatosOrdenados = _ordenarPorCidadeENome
            ? _candidatos
                .OrderBy(c => string.IsNullOrWhiteSpace(c.CandidatoCidade?.NomeCidade)
                    ? "zzzzzz"
                    : c.CandidatoCidade!.NomeCidade.Trim())
                .ThenBy(c => c.Nome)
                .ToList()
            : _candidatos
                .OrderBy(c => c.Nome)
                .ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);

                page.Header().Column(header =>
                {
                    if (cursilho is not null)
                    {
                        ComposeReportHeaderMcc(header, cursilho);
                    }

                    header.Item().PaddingTop(4).AlignCenter().Text("Lista de Cursilhistas")
                        .FontSize(13).Bold().FontColor(Colors.Blue.Darken2);

                    if (_ordenarPorCidadeENome)
                    {
                        header.Item().AlignCenter().Text("Ordenacao: Cidade e Nome")
                            .FontSize(9).FontColor(Colors.Grey.Darken2);
                    }
                    else
                    {
                        header.Item().AlignCenter().Text("Ordenacao: Nome (alfabetica)")
                            .FontSize(9).FontColor(Colors.Grey.Darken2);
                    }
                });

                page.Content().Column(column =>
                {
                    if (!candidatosOrdenados.Any())
                    {
                        column.Item().PaddingTop(20).AlignCenter().Text("Nenhum cursilhista encontrado.")
                            .FontSize(12).FontColor(Colors.Grey.Darken1);
                        return;
                    }

                    column.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(6); // Nome
                            columns.RelativeColumn(2); // Data nascimento
                            columns.RelativeColumn(2); // Telefone
                            columns.RelativeColumn(3); // Cidade
                            columns.RelativeColumn(2); // Anotacoes
                        });

                        table.Header(header =>
                        {
                            header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                .Padding(5).Text("NOME").FontSize(10).Bold();
                            header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                .Padding(5).Text("NASCTO").FontSize(10).AlignCenter().Bold();
                            header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                .Padding(5).Text("TELEFONE").FontSize(10).Bold();
                            header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                .Padding(5).Text("CIDADE").FontSize(10).Bold();
                            header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                .Padding(5).Text("ANOTACOES").FontSize(10).Bold();
                        });

                        foreach (var candidato in candidatosOrdenados)
                        {
                            table.Cell().Border(1).Padding(4)
                                .Text(candidato.Nome ?? string.Empty).FontSize(9);
                            
                            table.Cell().Border(1).Padding(4)
                                .Text(candidato.DataNascimento.ToString("dd/MM/yyyy")).FontSize(9);
                            
                            table.Cell().Border(1).Padding(4)
                                .Text(candidato.Telefones ?? string.Empty).FontSize(9);

                            table.Cell().Border(1).Padding(4)
                                .Text(candidato.CandidatoCidade?.NomeCidade ?? string.Empty).FontSize(9);

                            // Coluna propositalmente em branco para anotacoes manuais na impressao
                            table.Cell().Border(1).PaddingVertical(10).PaddingHorizontal(4)
                                .Text(string.Empty).FontSize(9);
                        }
                    });
                });

                page.Footer().Column(footer => { ComposeFooterMcc(footer); });
            });
        });

        return document.GeneratePdf();
    }
}


