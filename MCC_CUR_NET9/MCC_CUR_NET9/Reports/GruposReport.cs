using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Avalonia.Platform;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Helpers;
using System.ComponentModel;
using System.Text;

namespace MCC_CUR_NET9.Reports;

public class GruposReport : BaseQuestPDFReport
{
    private readonly StringBuilder _descricaoResponsavel = new();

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
                        
                        column.Item().PaddingTop(6).Border(1).BorderColor(Colors.Blue.Lighten2).Background(Colors.White).Column(grupoSection =>
                        {
                            grupoSection.Item().Background(Colors.Blue.Darken2).Padding(8).AlignCenter().Text(nomeGrupo)
                                .FontColor(Colors.White).Bold().FontSize(15);

                            grupoSection.Item().Padding(8).BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Column(responsaveisSection =>
                            {
                                responsaveisSection.Item().Text("Responsáveis")
                                    .FontSize(11).Bold().FontColor(Colors.Blue.Darken2);

                                if (responsaveis.Count == 0)
                                {
                                    responsaveisSection.Item().PaddingTop(2).Text("Nenhum responsável associado a este grupo.")
                                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                                }
                                else
                                {
                                    var nomesResponsaveis = string.Join(", ",
                                        responsaveis.Select(GetResponsavelDisplayName));

                                    responsaveisSection.Item().PaddingTop(2)
                                        .Text(nomesResponsaveis)
                                        .FontSize(9)
                                        .FontColor(Colors.Grey.Darken2);
                                }
                            });
                            
                            grupoSection.Item().Padding(8).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(4);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });
                                
                                table.Header(header =>
                                {
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(4).Text("NOME").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(4).Text("CIDADE").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(4).Text("PROFISSÃO").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(4).Text("ESTADO CIVIL").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(4).AlignCenter().Text("IDADE").FontSize(9).Bold();
                                    header.Cell().Border(1).Background(Colors.Grey.Lighten3)
                                        .Padding(4).Text("ESCOLARIDADE").FontSize(9).Bold();
                                });
                                
                                foreach (var candidato in candidatosDoGrupo)
                                {
                                    var nomeExibicao = string.IsNullOrWhiteSpace(candidato.NomeCracha)
                                        ? candidato.Nome
                                        : $"{candidato.Nome} ({candidato.NomeCracha})";

                                    table.Cell().Border(1).Padding(3)
                                        .Text(nomeExibicao).FontSize(8.5f);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(candidato.CandidatoCidade?.NomeCidade ?? "").FontSize(8.5f);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(candidato.Profissao ?? "").FontSize(8.5f);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(GetEstadoCivilLabel(candidato.EstadoCivil)).FontSize(8.5f);
                                    table.Cell().Border(1).Padding(3).AlignCenter()
                                        .Text(candidato.Idade?.ToString() ?? "").FontSize(8.5f);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(GetEscolaridadeLabel(candidato.Escolaridade)).FontSize(8.5f);
                                }
                            });

                            grupoSection.Item().Padding(8).AlignRight().Text($"Total de cursilhistas no grupo: {candidatosDoGrupo.Count}")
                                .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);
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
        var logoBytes = LoadLogoBytes();

        container.Border(1).BorderColor(Colors.Blue.Lighten2).Background(Colors.Grey.Lighten5).Padding(6).Column(headerColumn =>
        {
            headerColumn.Item().Row(row =>
            {
                row.ConstantItem(34).Height(34)
                    .Background(Colors.Transparent).Element(logoContainer =>
                    {
                        if (logoBytes is { Length: > 0 })
                        {
                            logoContainer.Padding(1).Image(logoBytes).FitArea();
                            return;
                        }

                        logoContainer.AlignCenter().AlignMiddle().Text("MCC")
                            .FontSize(8).Bold().FontColor(Colors.Blue.Darken2);
                    });

                row.RelativeItem().PaddingLeft(6).Column(titleColumn =>
                {
                    titleColumn.Item().Text("MOVIMENTO DE CURSILHOS DE CRISTANDADE")
                        .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);
                    titleColumn.Item().Text("RELATÓRIO POR GRUPOS")
                        .FontSize(11).Bold().FontColor(Colors.Black);
                });
            });

            if (cursilho == null)
            {
                return;
            }

            headerColumn.Item().PaddingTop(3).AlignCenter().Text(cursilho.DescricaoCursilho)
                .FontSize(10).Bold().FontColor(Colors.Blue.Darken2);

            headerColumn.Item().PaddingTop(3).Row(row =>
            {
                row.RelativeItem().Column(info =>
                {
                    info.Item().Text("Período").FontSize(7).Bold().FontColor(Colors.Grey.Darken2);
                    info.Item().Text(FormatPeriod(cursilho)).FontSize(8);
                });

                row.RelativeItem(2).Column(info =>
                {
                    info.Item().Text("Tema").FontSize(7).Bold().FontColor(Colors.Grey.Darken2);
                    info.Item().Text(cursilho.TemaCursilho ?? "-").FontSize(8);
                });

                row.RelativeItem(2).Column(info =>
                {
                    info.Item().Text("Lema").FontSize(7).Bold().FontColor(Colors.Grey.Darken2);
                    info.Item().Text(cursilho.LemaCursilho ?? "-").FontSize(8);
                });
            });
        });
    }

    private static byte[]? LoadLogoBytes()
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://MCC_CUR_NET9/Assets/LogoMCC-Flat.png"));
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return memory.ToArray();
        }
        catch
        {
            return null;
        }
    }

    private string GetResponsavelDisplayName(Responsavel responsavel)
    {
        _descricaoResponsavel.Clear();
        _descricaoResponsavel.Append(!string.IsNullOrWhiteSpace(responsavel.NomeCracha) 
            ? responsavel.NomeCracha : responsavel.Nome);

        if (responsavel.EhResponsavelGrupo)
        {
            if (responsavel.SexoPessoa == Sexo.Feminino)
            {
                _descricaoResponsavel.Append(" (Coordenadora do grupo)");
            }
            else
            {
                _descricaoResponsavel.Append(" (Coordenador do grupo)");
            }
        }

        if (!string.IsNullOrWhiteSpace(responsavel.Cidade?.NomeCidade))
        {
            _descricaoResponsavel.Append($" [ {responsavel.Cidade.NomeCidade} ]");
        }

        return _descricaoResponsavel.ToString();
    }

    private static string GetEstadoCivilLabel(EstadoCivil estadoCivil)
    {
        return estadoCivil.GetEnumDescription();
    }

    private static string GetEscolaridadeLabel(NivelEscolaridade escolaridade)
    {
        return escolaridade.GetEnumDescription();
    }
}