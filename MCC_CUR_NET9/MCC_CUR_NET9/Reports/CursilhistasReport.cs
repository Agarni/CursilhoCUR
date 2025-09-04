using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Reports;

public class CursilhistasReport : BaseQuestPDFReport
{
    private readonly bool _imprimirCracha;
    
    public CursilhistasReport(List<Candidato> candidatos, bool imprimirCracha = false) 
        : base(candidatos)
    {
        _imprimirCracha = imprimirCracha;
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
                        var titulo = _imprimirCracha ? "LISTA DE CURSILHISTAS - CRACHÁS" : "LISTA DE CURSILHISTAS";
                        ComposeHeader(column, cursilho, titulo);
                    }
                    
                    // Espaçamento
                    column.Item().PaddingVertical(15);
                    
                    // Agrupar por grupos
                    var candidatosPorGrupo = _candidatos
                        .GroupBy(c => c.Grupo?.Nome ?? "Sem Grupo")
                        .OrderBy(g => g.Key.Contains("#") ? "zzz" : g.Key);
                    
                    foreach (var grupo in candidatosPorGrupo)
                    {
                        // Nome do grupo
                        if (!grupo.Key.Contains("#"))
                        {
                            column.Item().PaddingTop(10).Text(grupo.Key)
                                .FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
                            
                            column.Item().PaddingBottom(5)
                                .LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        }
                        
                        // Tabela de candidatos
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(30); // #
                                columns.RelativeColumn(3);  // Nome
                                columns.RelativeColumn(2);  // Cidade
                                columns.RelativeColumn(2);  // Telefone/Crachá
                                if (!_imprimirCracha)
                                {
                                    columns.RelativeColumn(2);  // Email
                                }
                                columns.RelativeColumn(1);  // Idade
                            });
                            
                            // Header da tabela
                            table.Header(header =>
                            {
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                    .Padding(5).AlignCenter().Text("#").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                    .Padding(5).Text("NOME").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                    .Padding(5).Text("CIDADE").FontSize(10).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                    .Padding(5).Text(_imprimirCracha ? "CRACHÁ" : "TELEFONE").FontSize(10).Bold();
                                if (!_imprimirCracha)
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(5).Text("EMAIL").FontSize(10).Bold();
                                }
                                header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                    .Padding(5).AlignCenter().Text("IDADE").FontSize(10).Bold();
                            });
                            
                            // Dados dos candidatos
                            int contador = 1;
                            foreach (var candidato in grupo.OrderBy(c => c.Nome))
                            {
                                table.Cell().Border(1).Padding(3).AlignCenter()
                                    .Text(contador.ToString()).FontSize(9);
                                table.Cell().Border(1).Padding(3)
                                    .Text(candidato.Nome).FontSize(9);
                                table.Cell().Border(1).Padding(3)
                                    .Text(candidato.CandidatoCidade?.NomeCidade ?? "").FontSize(9);
                                table.Cell().Border(1).Padding(3)
                                    .Text(_imprimirCracha ? (candidato.NomeCracha ?? "") : (candidato.Telefones ?? "")).FontSize(9);
                                if (!_imprimirCracha)
                                {
                                    table.Cell().Border(1).Padding(3)
                                        .Text(candidato.Email ?? "").FontSize(8);
                                }
                                table.Cell().Border(1).Padding(3).AlignCenter()
                                    .Text(candidato.Idade?.ToString() ?? "").FontSize(9);
                                
                                contador++;
                            }
                        });
                        
                        // Espaço entre grupos
                        column.Item().PaddingBottom(15);
                    }
                });
                
                page.Footer().Column(footer =>
                {
                    ComposeFooter(footer);
                });
            });
        });
        
        return document.GeneratePdf();
    }
}