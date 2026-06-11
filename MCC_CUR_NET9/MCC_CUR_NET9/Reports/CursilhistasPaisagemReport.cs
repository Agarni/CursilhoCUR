using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Reports;

public class CursilhistasPaisagemReport : BaseQuestPDFReport
{
    private readonly bool _imprimirCracha;
    
    public CursilhistasPaisagemReport(List<Candidato> candidatos, bool imprimirCracha = false) 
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
                page.Size(PageSizes.A4.Landscape()); // Formato paisagem
                page.Margin(15);
                
                page.Content().Column(column =>
                {
                    // Header
                    if (_candidatos.Any())
                    {
                        var cursilho = _candidatos.First().Cursilho;
                        var titulo = _imprimirCracha ? "QUADRANTE - CRACHÁS (Paisagem)" : "QUADRANTE - LISTA COMPLETA (Paisagem)";
                        ComposeHeader(column, cursilho, titulo);
                    }
                    
                    // Espa�amento
                    column.Item().PaddingVertical(10);
                    
                    // Agrupar por grupos
                    var candidatosPorGrupo = _candidatos
                        .GroupBy(c => c.Grupo?.Nome ?? "Sem Grupo")
                        .OrderBy(g => g.Key.Contains("#") ? "zzz" : g.Key);
                    
                    foreach (var grupo in candidatosPorGrupo)
                    {
                        // Se��o do grupo com respons�veis
                        column.Item().PaddingTop(8).Row(row =>
                        {
                            row.RelativeItem().Background(Colors.Blue.Lighten4).Padding(8).Column(grupColumn =>
                            {
                                var textoGrupo = grupo.Key;
                                
                                if (!grupo.Key.Contains("#"))
                                {
                                    textoGrupo = $"GRUPO: {grupo.Key}";
                                }
                                
                                grupColumn.Item().Text(textoGrupo)
                                    .FontSize(12).Bold().FontColor(Colors.Blue.Darken2);
                            });
                        });
                        
                        // Tabela de candidatos em formato paisagem (mais colunas)
                        column.Item().PaddingTop(5).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(25); // #
                                columns.RelativeColumn(3);  // Nome
                                columns.RelativeColumn(2);  // Cidade
                                columns.RelativeColumn(2);  // Telefone/Crachá
                                if (!_imprimirCracha)
                                {
                                    columns.RelativeColumn(3);  // Email
                                }
                                columns.RelativeColumn(1);  // Idade
                                columns.RelativeColumn(2);  // Profissão
                                columns.RelativeColumn(2);  // Paróquia
                                columns.RelativeColumn(2);  // Padrinho
                            });
                            
                            // Header da tabela
                            table.Header(header =>
                            {
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).AlignCenter().Text("#").FontSize(8).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).Text("NOME").FontSize(8).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).Text("CIDADE").FontSize(8).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).Text(_imprimirCracha ? "CRACHÁ" : "TELEFONE").FontSize(8).Bold();
                                if (!_imprimirCracha)
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                        .Padding(3).Text("EMAIL").FontSize(8).Bold();
                                }
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).AlignCenter().Text("IDADE").FontSize(8).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).Text("PROFISSÃO").FontSize(8).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).Text("PARÓQUIA").FontSize(8).Bold();
                                header.Cell().Border(1).Background(Colors.Grey.Lighten2)
                                    .Padding(3).Text("PADRINHO").FontSize(8).Bold();
                            });
                            
                            // Dados dos candidatos
                            int contador = 1;
                            foreach (var candidato in grupo.OrderBy(c => c.Nome))
                            {
                                table.Cell().Border(1).Padding(2).AlignCenter()
                                    .Text(contador.ToString()).FontSize(7);
                                table.Cell().Border(1).Padding(2)
                                    .Text(candidato.Nome).FontSize(8);
                                table.Cell().Border(1).Padding(2)
                                    .Text(candidato.CandidatoCidade?.NomeCidade ?? "").FontSize(7);
                                table.Cell().Border(1).Padding(2)
                                    .Text(_imprimirCracha ? (candidato.NomeCracha ?? "") : (candidato.Telefones ?? "")).FontSize(7);
                                if (!_imprimirCracha)
                                {
                                    table.Cell().Border(1).Padding(2)
                                        .Text(candidato.Email ?? "").FontSize(7);
                                }
                                table.Cell().Border(1).Padding(2).AlignCenter()
                                    .Text(candidato.Idade?.ToString() ?? "").FontSize(7);
                                table.Cell().Border(1).Padding(2)
                                    .Text(candidato.Profissao ?? "").FontSize(7);
                                table.Cell().Border(1).Padding(2)
                                    .Text(candidato.Paroquia ?? "").FontSize(7);
                                table.Cell().Border(1).Padding(2)
                                    .Text(candidato.NomePadrinho ?? "").FontSize(7);
                                
                                contador++;
                            }
                        });
                        
                        // Espa�o entre grupos
                        column.Item().PaddingBottom(10);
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