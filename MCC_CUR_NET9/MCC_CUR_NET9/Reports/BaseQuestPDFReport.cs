using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Reports;

// Classe base para todos os relatórios
public abstract class BaseQuestPDFReport
{
    protected readonly List<Candidato> _candidatos;
    
    public BaseQuestPDFReport(List<Candidato> candidatos)
    {
        _candidatos = candidatos ?? new List<Candidato>();
    }
    
    public abstract byte[] GeneratePDF();
    
    protected string FormatPeriod(Cursilho cursilho)
    {
        if (cursilho.DataInicioCUR.Month == cursilho.DataFimCUR.Month)
        {
            return $"{cursilho.DataInicioCUR:dd} a {cursilho.DataFimCUR:dd} de {cursilho.DataFimCUR:MMMM} de {cursilho.DataFimCUR:yyyy}";
        }
        else
        {
            return $"{cursilho.DataInicioCUR:dd/MM} a {cursilho.DataFimCUR:dd} de {cursilho.DataFimCUR:MMMM} de {cursilho.DataFimCUR:yyyy}";
        }
    }
    
    protected void ComposeHeader(ColumnDescriptor column, Cursilho cursilho, string reportTitle)
    {
        column.Item().Border(1).Background(Colors.Grey.Lighten4).Padding(15).Column(headerColumn =>
        {
            // Logo placeholder
            headerColumn.Item().AlignCenter().Text("?").FontSize(32).FontColor(Colors.Blue.Darken2);
            
            // Título principal
            headerColumn.Item().PaddingTop(5).AlignCenter().Text("MOVIMENTO DE CURSILHOS DE CRISTANDADE")
                .FontSize(16).FontColor(Colors.Blue.Darken2).Bold();
            
            headerColumn.Item().AlignCenter().Text($"DIOCESE DE {cursilho.Cidade?.NomeCidade?.ToUpper() ?? "JABOTICABAL"}")
                .FontSize(14).FontColor(Colors.Blue.Darken1);
            
            // Título do relatório
            headerColumn.Item().PaddingTop(15).AlignCenter().Text(reportTitle)
                .FontSize(18).FontColor(Colors.Black).Bold();
            
            // Informações do cursilho
            headerColumn.Item().PaddingTop(10).AlignCenter().Text($"CURSILHO: {cursilho.DescricaoCursilho}")
                .FontSize(14).Bold();
            
            headerColumn.Item().AlignCenter().Text($"PERÍODO: {FormatPeriod(cursilho)}")
                .FontSize(13);
            
            if (!string.IsNullOrEmpty(cursilho.TemaCursilho))
            {
                headerColumn.Item().PaddingTop(5).AlignCenter().Text($"TEMA: \"{cursilho.TemaCursilho}\"")
                    .FontSize(12).Italic().FontColor(Colors.Blue.Darken1);
            }
        });
    }

    protected static void ComposeFooter(ColumnDescriptor column)
    {
        column.Item().Border(1).Background(Colors.Grey.Lighten5).Padding(8).Row(row =>
        {
            row.RelativeItem().AlignLeft().Text($"Gerado em: {DateTime.Now:dd/MM/yyyy 'às' HH:mm}")
                .FontSize(9).FontColor(Colors.Grey.Darken1);

            row.RelativeItem().AlignCenter().Text("Sistema MCC CUR")
                .FontSize(9).FontColor(Colors.Grey.Darken1).Italic();

            row.RelativeItem().AlignRight().Text(text =>
            {
                text.Span("Página ").FontSize(9).FontColor(Colors.Grey.Darken1);
                text.CurrentPageNumber().FontSize(9).FontColor(Colors.Blue.Medium);
                text.Span(" de ").FontSize(9).FontColor(Colors.Grey.Darken1);
                text.TotalPages().FontSize(9).FontColor(Colors.Blue.Medium);
            });
        });
    }
    
    protected static void ComposeFooterMcc(ColumnDescriptor column)
    {
        column.Item().Border(1).Background(Colors.Grey.Lighten5).Padding(8).Row(row =>
        {
            row.RelativeItem().AlignCenter().Text("Movimento de Cursilhos de Cristandade - MCC - Diocese de Jaboticabal")
                .FontSize(9).FontColor(Colors.Grey.Darken1).Italic();
        });
    }
}