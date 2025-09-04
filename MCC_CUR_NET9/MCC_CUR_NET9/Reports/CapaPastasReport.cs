using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Reports;

public class CapaPastasReport : BaseQuestPDFReport
{
    private readonly string? _imagemPath;
    
    public CapaPastasReport(List<Candidato> candidatos, string? imagemPath = null) : base(candidatos)
    {
        _imagemPath = imagemPath;
    }
    
    public override byte[] GeneratePDF()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                
                // Obter grupos únicos com responsáveis
                var grupos = _candidatos
                    .Where(c => c.Grupo != null && !c.Grupo.Nome.Contains("#"))
                    .GroupBy(c => c.Grupo!)
                    .Select(g => g.Key)
                    .Distinct()
                    .OrderBy(g => g.Nome);
                
                bool isFirstPage = true;
                
                foreach (var grupo in grupos)
                {
                    if (!isFirstPage)
                    {
                        page.Content().PageBreak();
                    }
                    
                    page.Content().Column(column =>
                    {
                        // Espaçamento superior
                        column.Item().PaddingTop(50);
                        
                        // Logo/Imagem (se fornecida)
                        if (!string.IsNullOrEmpty(_imagemPath) && File.Exists(_imagemPath))
                        {
                            column.Item().AlignCenter().Height(100)
                                .Image(_imagemPath).FitArea();
                            
                            column.Item().PaddingVertical(20);
                        }
                        else
                        {
                            // Placeholder para logo
                            column.Item().AlignCenter().Border(2).BorderColor(Colors.Grey.Medium)
                                .Width(150).Height(100).AlignCenter().AlignMiddle()
                                .Text("?").FontSize(48).FontColor(Colors.Blue.Darken2);
                            
                            column.Item().PaddingVertical(20);
                        }
                        
                        // Título principal
                        column.Item().AlignCenter().Text("MOVIMENTO DE CURSILHOS")
                            .FontSize(24).Bold().FontColor(Colors.Blue.Darken3);
                        
                        column.Item().AlignCenter().Text("DE CRISTANDADE")
                            .FontSize(24).Bold().FontColor(Colors.Blue.Darken3);
                        
                        // Espaçamento
                        column.Item().PaddingVertical(30);
                        
                        // Informações do Cursilho
                        if (_candidatos.Any())
                        {
                            var cursilho = _candidatos.First().Cursilho;
                            
                            column.Item().Border(2).BorderColor(Colors.Blue.Darken1)
                                .Background(Colors.Blue.Lighten5).Padding(20).Column(infoColumn =>
                            {
                                infoColumn.Item().AlignCenter().Text("CURSILHO")
                                    .FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                                
                                infoColumn.Item().PaddingVertical(5).AlignCenter()
                                    .Text(cursilho.DescricaoCursilho)
                                    .FontSize(18).FontColor(Colors.Blue.Darken1);
                                
                                infoColumn.Item().AlignCenter().Text(FormatPeriod(cursilho))
                                    .FontSize(16).FontColor(Colors.Blue.Darken1);
                                
                                if (!string.IsNullOrEmpty(cursilho.TemaCursilho))
                                {
                                    infoColumn.Item().PaddingTop(10).AlignCenter()
                                        .Text($"TEMA: {cursilho.TemaCursilho}")
                                        .FontSize(14).Italic().FontColor(Colors.Blue.Darken1);
                                }
                            });
                        }
                        
                        // Espaçamento
                        column.Item().PaddingVertical(40);
                        
                        // Nome do Grupo - Destaque principal
                        column.Item().Border(3).BorderColor(Colors.Green.Darken2)
                            .Background(Colors.Green.Lighten4).Padding(25).Column(grupoColumn =>
                        {
                            grupoColumn.Item().AlignCenter().Text("GRUPO")
                                .FontSize(28).Bold().FontColor(Colors.Green.Darken3);
                            
                            grupoColumn.Item().PaddingTop(10).AlignCenter()
                                .Text(grupo.Nome.ToUpper())
                                .FontSize(32).Bold().FontColor(Colors.Green.Darken2);
                            
                            // Aqui poderia buscar e exibir responsáveis do grupo
                            grupoColumn.Item().PaddingTop(15).AlignCenter()
                                .Text("Responsáveis: [A ser carregado]")
                                .FontSize(16).FontColor(Colors.Green.Darken1);
                        });
                        
                        // Espaçamento
                        column.Item().PaddingVertical(30);
                        
                        // Informações adicionais
                        column.Item().Border(1).BorderColor(Colors.Grey.Medium)
                            .Background(Colors.Grey.Lighten5).Padding(15).Column(footerColumn =>
                        {
                            footerColumn.Item().AlignCenter().Text("DIOCESE DE JABOTICABAL")
                                .FontSize(14).FontColor(Colors.Grey.Darken2);
                            
                            footerColumn.Item().AlignCenter().Text($"Gerado em: {DateTime.Now:dd/MM/yyyy}")
                                .FontSize(12).FontColor(Colors.Grey.Darken1);
                        });
                    });
                    
                    isFirstPage = false;
                }
                
                // Se não há grupos, criar uma página padrão
                if (!grupos.Any())
                {
                    page.Content().Column(column =>
                    {
                        column.Item().AlignCenter().AlignMiddle().Text("NENHUM GRUPO ENCONTRADO")
                            .FontSize(20).FontColor(Colors.Grey.Darken1);
                    });
                }
            });
        });
        
        return document.GeneratePdf();
    }
}