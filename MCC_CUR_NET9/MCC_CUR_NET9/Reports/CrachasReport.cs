using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Reports;

public class CrachasReport : BaseQuestPDFReport
{
    private readonly string _corNome;
    private readonly string _corCidade;
    private readonly bool _imprimeCandidatos;
    
    public CrachasReport(List<Candidato> candidatos, string corNome = "#2196F3", string corCidade = "#4CAF50", bool imprimeCandidatos = true) 
        : base(candidatos)
    {
        _corNome = corNome;
        _corCidade = corCidade;
        _imprimeCandidatos = imprimeCandidatos;
    }
    
    public override byte[] GeneratePDF()
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                
                page.Content().Column(column =>
                {
                    // Header
                    if (_candidatos.Any())
                    {
                        var cursilho = _candidatos.First().Cursilho;
                        var titulo = _imprimeCandidatos ? "CRACHÁS DOS CANDIDATOS" : "CRACHÁS DOS RESPONSÁVEIS";
                        ComposeHeader(column, cursilho, titulo);
                    }
                    
                    // Espa�amento
                    column.Item().PaddingVertical(15);
                    
                    // Instru��es de impress�o
                    column.Item().Background(Colors.Yellow.Lighten4).Border(1).BorderColor(Colors.Orange.Medium)
                        .Padding(10).Text("INSTRUÇÕES: Imprima em papel cartão ou papel fotográfico. Recorte nas linhas e plastifique se necessário.")
                        .FontSize(10).Italic();
                    
                    column.Item().PaddingVertical(10);
                    
                    // Grid de crach�s (3 colunas x v�rias linhas)
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(); // Coluna 1
                            columns.RelativeColumn(); // Coluna 2  
                            columns.RelativeColumn(); // Coluna 3
                        });
                        
                        int contador = 0;
                        foreach (var candidato in _candidatos)
                        {
                            table.Cell().Border(2).BorderColor(Colors.Grey.Medium).Padding(12).Height(120).Column(crachaColumn =>
                            {
                                // Logo/S�mbolo no topo
                                crachaColumn.Item().AlignCenter().Text("?")
                                    .FontSize(20).FontColor(Colors.Blue.Darken2);
                                
                                // Nome (com cor personalizada)
                                crachaColumn.Item().PaddingTop(8).AlignCenter()
                                    .Text(candidato.NomeCracha ?? candidato.Nome)
                                    .FontSize(16).Bold()
                                    .FontColor(GetColorFromHex(_corNome));
                                
                                // Linha separadora
                                crachaColumn.Item().PaddingVertical(5)
                                    .LineHorizontal(1).LineColor(Colors.Grey.Medium);
                                
                                // Cidade (com cor personalizada)
                                crachaColumn.Item().AlignCenter()
                                    .Text(candidato.CandidatoCidade?.NomeCidade ?? "")
                                    .FontSize(12).Bold()
                                    .FontColor(GetColorFromHex(_corCidade));
                                
                                // Grupo (se n�o for #Sem Grupo#)
                                if (candidato.Grupo != null && !candidato.Grupo.Nome.Contains("#"))
                                {
                                    crachaColumn.Item().PaddingTop(8).AlignCenter()
                                        .Text(candidato.Grupo.Nome)
                                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                                }
                                
                                // Rodap� do crach�
                                crachaColumn.Item().AlignBottom().AlignCenter()
                                    .Text("MCC")
                                    .FontSize(8).FontColor(Colors.Blue.Darken1).Bold();
                            });
                            
                            contador++;
                            
                            // Nova linha a cada 3 crach�s
                            if (contador % 3 == 0 && contador < _candidatos.Count)
                            {
                                // As pr�ximas c�lulas ser�o automaticamente na pr�xima linha
                            }
                        }
                        
                        // Completar linha se necess�rio
                        while (contador % 3 != 0)
                        {
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2); // C�lula vazia
                            contador++;
                        }
                    });
                });
                
                page.Footer().Column(footer =>
                {
                    ComposeFooter(footer);
                });
            });
        });
        
        return document.GeneratePdf();
    }
    
    private string GetColorFromHex(string hexColor)
    {
        // Mapear cores hex para cores QuestPDF
        return hexColor.ToLower() switch
        {
            "#2196f3" or "#1976d2" or "#0d6efd" => Colors.Blue.Medium,
            "#4caf50" or "#388e3c" or "#198754" => Colors.Green.Medium,
            "#ff9800" or "#f57c00" or "#fd7e14" => Colors.Orange.Medium,
            "#e91e63" or "#c2185b" => Colors.Pink.Medium,
            "#9c27b0" or "#7b1fa2" => Colors.Purple.Medium,
            "#f44336" or "#d32f2f" or "#dc3545" => Colors.Red.Medium,
            "#795548" or "#5d4037" => Colors.Brown.Medium,
            "#607d8b" or "#455a64" => Colors.BlueGrey.Medium,
            _ => Colors.Black
        };
    }
}