using MCC_CUR_NET9.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MCC_CUR_NET9.Reports;

public class FinanceiroReport : BaseQuestPDFReport
{
    public FinanceiroReport(List<Candidato> candidatos) : base(candidatos)
    {
    }

    public override byte[] GeneratePDF()
    {
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho;
        var taxaResponsavel = cursilho?.TaxaResponsavel ?? 0m;
        var taxaCursilhista = cursilho?.TaxaCursilhista ?? 0m;

        var responsaveis = cursilho?.Responsaveis?
            .Where(r => r.TipoFuncao is not (TipoFuncao.DiretorEspiritual or TipoFuncao.AuxiliarReligioso))
            .OrderBy(r => r.Nome)
            .ToList() ?? [];

        var cidades = _candidatos
            .Select(c => string.IsNullOrWhiteSpace(c.CandidatoCidade?.NomeCidade) ? "Sem cidade" : c.CandidatoCidade!.NomeCidade)
            .Concat(responsaveis.Select(r => string.IsNullOrWhiteSpace(r.Cidade?.NomeCidade) ? "Sem cidade" : r.Cidade!.NomeCidade))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(nome => nome)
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
                    header.Item().PaddingTop(4).AlignCenter().Text("Relatório Financeiro por Cidade")
                        .FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                    header.Item().AlignCenter().Text($"Taxa Responsável: {FormatCurrency(taxaResponsavel)} | Taxa Cursilhista: {FormatCurrency(taxaCursilhista)}")
                        .FontSize(10).FontColor(Colors.Grey.Darken2);
                });

                page.Content().Column(column =>
                {
                    if (!cidades.Any())
                    {
                        column.Item().PaddingTop(20).AlignCenter().Text("Sem dados para relatório financeiro.")
                            .FontSize(12).FontColor(Colors.Grey.Darken1);
                        return;
                    }

                    var totalGeralResponsaveis = 0;
                    var totalGeralCursilhistas = 0;
                    var totalGeralValorResponsaveis = 0m;
                    var totalGeralValorCursilhistas = 0m;

                    foreach (var cidade in cidades)
                    {
                        var responsaveisCidade = responsaveis
                            .Where(r => string.Equals(string.IsNullOrWhiteSpace(r.Cidade?.NomeCidade) ? "Sem cidade" : r.Cidade!.NomeCidade, cidade, StringComparison.OrdinalIgnoreCase))
                            .ToList();

                        var cursilhistasCidade = _candidatos
                            .Where(c => string.Equals(string.IsNullOrWhiteSpace(c.CandidatoCidade?.NomeCidade) ? "Sem cidade" : c.CandidatoCidade!.NomeCidade, cidade, StringComparison.OrdinalIgnoreCase))
                            .ToList();

                        var qtdResponsaveis = responsaveisCidade.Count;
                        var qtdCursilhistas = cursilhistasCidade.Count;
                        var totalResponsaveis = qtdResponsaveis * taxaResponsavel;
                        var totalCursilhistas = qtdCursilhistas * taxaCursilhista;
                        var totalCidade = totalResponsaveis + totalCursilhistas;

                        totalGeralResponsaveis += qtdResponsaveis;
                        totalGeralCursilhistas += qtdCursilhistas;
                        totalGeralValorResponsaveis += totalResponsaveis;
                        totalGeralValorCursilhistas += totalCursilhistas;

                        column.Item().PaddingTop(10).Column(section =>
                        {
                            section.Item().Background(Colors.Blue.Lighten5).Padding(6).Text(cidade)
                                .FontSize(12).Bold().FontColor(Colors.Blue.Darken2);

                            section.Item().PaddingTop(4).Text("Responsáveis")
                                .FontSize(10).Bold().FontColor(Colors.Grey.Darken3);

                            if (!responsaveisCidade.Any())
                            {
                                section.Item().Text("Nenhum responsável nesta cidade.").FontSize(9).Italic();
                            }
                            else
                            {
                                section.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(4);
                                        columns.RelativeColumn(2);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("NOME").FontSize(9).Bold();
                                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("EQUIPE").FontSize(9).Bold();
                                    });

                                    foreach (var responsavel in responsaveisCidade)
                                    {
                                        var nome = string.IsNullOrWhiteSpace(responsavel.NomeCracha)
                                            ? responsavel.Nome
                                            : $"{responsavel.Nome} ({responsavel.NomeCracha})";

                                        table.Cell().Border(1).Padding(3).Text(nome).FontSize(9);
                                        table.Cell().Border(1).Padding(3).Text(responsavel.Equipe is Equipe.Vanguarda or Equipe.AuxiliarVanguarda 
                                            ? "Vanguarda" : "Retaguarda").FontSize(9);
                                    }
                                });
                            }

                            section.Item().PaddingTop(5).Text("Cursilhistas")
                                .FontSize(10).Bold().FontColor(Colors.Grey.Darken3);

                            if (!cursilhistasCidade.Any())
                            {
                                section.Item().Text("Nenhum cursilhista nesta cidade.").FontSize(9).Italic();
                            }
                            else
                            {
                                section.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(4);
                                        columns.RelativeColumn(2);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("NOME").FontSize(9).Bold();
                                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(3).Text("GRUPO").FontSize(9).Bold();
                                    });

                                    foreach (var cursilhista in cursilhistasCidade.OrderBy(c => c.Nome))
                                    {
                                        var nome = string.IsNullOrWhiteSpace(cursilhista.NomeCracha)
                                            ? cursilhista.Nome
                                            : $"{cursilhista.Nome} ({cursilhista.NomeCracha})";

                                        table.Cell().Border(1).Padding(3).Text(nome).FontSize(9);
                                        table.Cell().Border(1).Padding(3).Text(cursilhista.Grupo?.Nome ?? string.Empty).FontSize(9);
                                    }
                                });
                            }

                            section.Item().PaddingTop(6).Background(Colors.Grey.Lighten4).Padding(6).Column(total =>
                            {
                                total.Item().Text($"Responsáveis: {qtdResponsaveis} x {FormatCurrency(taxaResponsavel)} = {FormatCurrency(totalResponsaveis)}").FontSize(9).Bold();
                                total.Item().Text($"Cursilhistas: {qtdCursilhistas} x {FormatCurrency(taxaCursilhista)} = {FormatCurrency(totalCursilhistas)}").FontSize(9).Bold();
                                total.Item().Text($"Total da cidade: {FormatCurrency(totalCidade)}").FontSize(10).Bold().FontColor(Colors.Blue.Darken2);
                            });
                        });
                    }

                    // Linha separadora elegante
                    column.Item().PaddingBottom(8).LineHorizontal(1.5f).LineColor(Colors.Grey.Darken2);

                    // Totalizador Geral
                    var totalGeralValor = totalGeralValorResponsaveis + totalGeralValorCursilhistas;
                    column.Item().EnsureSpace(110).PaddingTop(20).Column(geral =>
                    {
                        geral.Item().Background(Colors.Grey.Lighten2).Padding(6).Text("TOTALIZADOR GERAL")
                            .FontSize(12).Bold().FontColor(Colors.Grey.Darken3).AlignCenter().LetterSpacing(0.05f);

                        geral.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Darken2).Padding(4)
                                    .Text("CATEGORIA").FontSize(9).Bold().FontColor(Colors.Grey.Darken3);
                                header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Darken2).Padding(4).AlignCenter()
                                    .Text("QTD").FontSize(9).Bold().FontColor(Colors.Grey.Darken3);
                                header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Darken2).Padding(4).AlignCenter()
                                    .Text("TAXA UNIT.").FontSize(9).Bold().FontColor(Colors.Grey.Darken3);
                                header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Darken2).Padding(4).AlignCenter()
                                    .Text("SUBTOTAL").FontSize(9).Bold().FontColor(Colors.Grey.Darken3);
                            });

                            table.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text("Responsáveis").FontSize(10).FontColor(Colors.Grey.Darken3);
                            table.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter()
                                .Text(totalGeralResponsaveis.ToString()).FontSize(10).FontColor(Colors.Grey.Darken3);
                            table.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter()
                                .Text(FormatCurrency(taxaResponsavel)).FontSize(10).FontColor(Colors.Grey.Darken3);
                            table.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter()
                                .Text(FormatCurrency(totalGeralValorResponsaveis)).FontSize(10).FontColor(Colors.Grey.Darken3);

                            table.Cell().Padding(5)
                                .Text("Cursilhistas").FontSize(10).FontColor(Colors.Grey.Darken3);
                            table.Cell().Padding(5).AlignCenter()
                                .Text(totalGeralCursilhistas.ToString()).FontSize(10).FontColor(Colors.Grey.Darken3);
                            table.Cell().Padding(5).AlignCenter()
                                .Text(FormatCurrency(taxaCursilhista)).FontSize(10).FontColor(Colors.Grey.Darken3);
                            table.Cell().Padding(5).AlignCenter()
                                .Text(FormatCurrency(totalGeralValorCursilhistas)).FontSize(10).FontColor(Colors.Grey.Darken3);
                        });

                        geral.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        geral.Item().PaddingTop(6).AlignRight()
                            .Text($"TOTAL GERAL:  {FormatCurrency(totalGeralValor)}")
                            .FontSize(13).Bold().FontColor(Colors.Grey.Darken3);
                    });
                });

                page.Footer().Column(footer => { ComposeFooterMcc(footer); });
            });
        });

        return document.GeneratePdf();
    }

    private static string FormatCurrency(decimal value)
    {
        return $"R$ {value:N2}";
    }
}


