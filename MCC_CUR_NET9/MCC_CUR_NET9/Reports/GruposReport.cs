using QuestPDF.Fluent;
using QuestPDF.Helpers;
using MCC_CUR_NET9.Models;

namespace MCC_CUR_NET9.Reports;

public class GruposReport : BaseQuestPDFReport
{
    public GruposReport(List<Candidato> candidatos) : base(candidatos)
    {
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
                        ComposeHeader(column, cursilho, "RELATÓRIO POR GRUPOS");
                    }
                    
                    // Espa�amento
                    column.Item().PaddingVertical(15);
                    
                    // Agrupar por grupos
                    var candidatosPorGrupo = _candidatos
                        .GroupBy(c => c.Grupo)
                        .OrderBy(g => g.Key?.Nome != null && g.Key.Nome.Contains("#") ? "zzz" : g.Key?.Nome ?? "");
                    var gruposList = candidatosPorGrupo.ToList(); // Evita múltipla enumeração
                    for (int i = 0; i < gruposList.Count; i++)
                    {
                        var grupo = gruposList[i];
                        var grupoInfo = grupo.Key;
                        
                        // Se��o do grupo
                        column.Item().PaddingVertical(10).Border(1).Background(Colors.Blue.Lighten5).Column(grupoSection =>
                        {
                            // T�tulo do grupo com respons�veis
                            grupoSection.Item().Background(Colors.Blue.Darken2).Padding(10).Text(text =>
                            {
                                text.Span($"GRUPO: {grupoInfo.Nome}").FontColor(Colors.White).Bold().FontSize(14);
                                
                                // Aqui deveria buscar respons�veis do banco
                                // Por simplicidade, vamos mostrar placeholder
                                if (!grupoInfo.Nome.Contains("#"))
                                {
                                    text.Span(" - Respons�vel: [A ser carregado do banco]").FontColor(Colors.White).FontSize(11);
                                }
                            });
                            
                            // Estat�sticas do grupo
                            grupoSection.Item().Padding(10).Row(statsRow =>
                            {
                                statsRow.RelativeItem().Background(Colors.Green.Lighten4).Padding(8).Column(stats =>
                                {
                                    stats.Item().Text($"Total de Candidatos: {grupo.Count()}")
                                        .FontSize(12).Bold();
                                    
                                    var homens = grupo.Count(c => c.SexoPessoa == Sexo.Masculino);
                                    var mulheres = grupo.Count(c => c.SexoPessoa == Sexo.Feminino);
                                    
                                    stats.Item().Text($"Homens: {homens} | Mulheres: {mulheres}")
                                        .FontSize(11);
                                    
                                    var idadeMedia = grupo.Where(c => c.Idade.HasValue && c.Idade != null)
                                        .Select(c => c.Idade!.Value).DefaultIfEmpty(0).Average();
                                    
                                    stats.Item().Text($"Idade M�dia: {idadeMedia:F1} anos")
                                        .FontSize(11);
                                });
                            });
                            
                            // Lista de candidatos do grupo
                            grupoSection.Item().Padding(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(30); // #
                                    columns.RelativeColumn(3);  // Nome
                                    columns.RelativeColumn(2);  // Cidade
                                    columns.RelativeColumn(2);  // Telefone
                                    columns.RelativeColumn(1);  // Idade
                                    columns.RelativeColumn(2);  // Par�quia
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
                                        .Padding(5).Text("TELEFONE").FontSize(10).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(5).AlignCenter().Text("IDADE").FontSize(10).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(5).Text("PAR�QUIA").FontSize(10).Bold();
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
                                        .Text(candidato.Telefones ?? "").FontSize(9);
                                    table.Cell().Border(1).Padding(3).AlignCenter()
                                        .Text(candidato.Idade?.ToString() ?? "").FontSize(9);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(candidato.Paroquia ?? "").FontSize(9);
                                    
                                    contador++;
                                }
                            });
                        });
                        
                        // Nova p�gina para cada grupo (exceto o �ltimo)
                        if (i < gruposList.Count - 1)
                        {
                            column.Item().PageBreak();
                        }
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