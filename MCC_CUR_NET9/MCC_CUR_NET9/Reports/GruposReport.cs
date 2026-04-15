using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;
using System.ComponentModel;

namespace MCC_CUR_NET9.Reports;

public class GruposReport : BaseQuestPDFReport
{
    public GruposReport(List<Candidato> candidatos) : base(candidatos)
    {
    }
    
    public override byte[] GeneratePDF()
    {
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho;
        var gruposList = _candidatos
            .GroupBy(c => c.GrupoId)
            .Select(grupo => new
            {
                Grupo = grupo.First().Grupo,
                Candidatos = grupo.OrderBy(c => c.Nome).ToList()
            })
            .OrderBy(grupo => grupo.Grupo?.Nome != null && grupo.Grupo.Nome.Contains("#") ? "zzz" : grupo.Grupo?.Nome ?? string.Empty)
            .ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);

                page.Header().Element(header =>
                {
                    ComposeReportHeader(header, cursilho);
                });
                
                page.Content().Column(column =>
                {
                    if (!gruposList.Any())
                    {
                        column.Item().PaddingTop(20).AlignCenter().Text("NENHUM GRUPO ENCONTRADO")
                            .FontSize(18).FontColor(Colors.Grey.Darken1);
                        return;
                    }
                    
                    for (int i = 0; i < gruposList.Count; i++)
                    {
                        var grupo = gruposList[i];
                        var grupoInfo = grupo.Grupo;
                        var candidatosDoGrupo = grupo.Candidatos;
                        var responsaveis = (grupoInfo?.Responsaveis ?? Enumerable.Empty<Responsavel>())
                            .OrderByDescending(responsavel => responsavel.EhResponsavelGrupo)
                            .ThenBy(responsavel => responsavel.Nome)
                            .ToList();
                        var nomeGrupo = grupoInfo?.Nome ?? "Sem grupo";
                        
                        column.Item().PaddingTop(10).Border(1).BorderColor(Colors.Blue.Lighten2).Background(Colors.White).Column(grupoSection =>
                        {
                            grupoSection.Item().Background(Colors.Blue.Darken2).Padding(12).AlignCenter().Text(nomeGrupo)
                                .FontColor(Colors.White).Bold().FontSize(18);

                            grupoSection.Item().Padding(12).BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Column(responsaveisSection =>
                            {
                                responsaveisSection.Item().Text("Responsáveis")
                                    .FontSize(12).Bold().FontColor(Colors.Blue.Darken2);

                                if (responsaveis.Count == 0)
                                {
                                    responsaveisSection.Item().PaddingTop(4).Text("Nenhum responsável associado a este grupo.")
                                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                                }
                                else
                                {
                                    foreach (var responsavel in responsaveis)
                                    {
                                        var papel = GetResponsavelLabel(responsavel);
                                        responsaveisSection.Item().PaddingTop(4).Text(text =>
                                        {
                                            text.Span(responsavel.Nome).FontSize(10).Bold();
                                            text.Span($" - {papel}").FontSize(10).FontColor(Colors.Grey.Darken2);
                                        });
                                    }
                                }
                            });
                            
                            grupoSection.Item().Padding(12).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(4);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                });
                                
                                table.Header(header =>
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(6).Text("NOME").FontSize(10).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(6).Text("CIDADE").FontSize(10).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(6).Text("PROFISSÃO").FontSize(10).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(6).Text("ESTADO CIVIL").FontSize(10).Bold();
                                });
                                
                                foreach (var candidato in candidatosDoGrupo)
                                {
                                    table.Cell().Border(1).Padding(5)
                                        .Text(candidato.Nome).FontSize(9);
                                    table.Cell().Border(1).Padding(5)
                                        .Text(candidato.CandidatoCidade?.NomeCidade ?? "").FontSize(9);
                                    table.Cell().Border(1).Padding(5)
                                        .Text(candidato.Profissao ?? "").FontSize(9);
                                    table.Cell().Border(1).Padding(5)
                                        .Text(GetEstadoCivilLabel(candidato.EstadoCivil)).FontSize(9);
                                }
                            });

                            grupoSection.Item().Padding(12).AlignRight().Text($"Total de cursilhistas no grupo: {candidatosDoGrupo.Count}")
                                .FontSize(11).Bold().FontColor(Colors.Blue.Darken2);
                        });
                        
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

    private void ComposeReportHeader(QuestPDF.Infrastructure.IContainer container, Cursilho? cursilho)
    {
        container.Border(1).BorderColor(Colors.Grey.Lighten2).Background(Colors.Grey.Lighten5).Padding(12).Column(headerColumn =>
        {
            headerColumn.Item().AlignCenter().Text("RELATÓRIO POR GRUPOS")
                .FontSize(18).Bold().FontColor(Colors.Blue.Darken2);

            if (cursilho == null)
            {
                return;
            }

            headerColumn.Item().PaddingTop(4).AlignCenter().Text(cursilho.DescricaoCursilho)
                .FontSize(16).Bold();

            headerColumn.Item().PaddingTop(8).Row(row =>
            {
                row.RelativeItem().Column(info =>
                {
                    info.Item().Text("Período").FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                    info.Item().Text(FormatPeriod(cursilho)).FontSize(10);
                });

                row.RelativeItem(2).Column(info =>
                {
                    info.Item().Text("Tema").FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                    info.Item().Text(cursilho.TemaCursilho ?? "-").FontSize(10);
                });

                row.RelativeItem(2).Column(info =>
                {
                    info.Item().Text("Lema").FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                    info.Item().Text(cursilho.LemaCursilho ?? "-").FontSize(10);
                });
            });
        });
    }

    private static string GetResponsavelLabel(Responsavel responsavel)
    {
        if (responsavel.EhResponsavelGrupo)
        {
            return "Responsável de grupo";
        }

        if (!string.IsNullOrWhiteSpace(responsavel.Funcao))
        {
            return responsavel.Funcao;
        }

        return GetEnumDescription(responsavel.TipoFuncao);
    }

    private static string GetEstadoCivilLabel(EstadoCivil estadoCivil)
    {
        return GetEnumDescription(estadoCivil);
    }

    private static string GetEnumDescription<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        var member = typeof(TEnum).GetMember(value.ToString()).FirstOrDefault();
        var description = member?.GetCustomAttributes(typeof(DescriptionAttribute), false)
            .OfType<DescriptionAttribute>()
            .FirstOrDefault();

        return description?.Description ?? value.ToString();
    }
}