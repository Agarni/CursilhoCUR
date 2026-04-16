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
        var cursilho = _candidatos.FirstOrDefault()?.Cursilho;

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
                });
                
                page.Content().Column(column =>
                {
                    if (cursilho is not null)
                    {
                        var responsaveis = GetResponsaveisCursilho(cursilho);
                        ComposeResponsaveisSection(column, responsaveis);
                    }
                    
                    // Espaçamento
                    column.Item().PaddingVertical(5);
                    
                    // Agrupar por grupos
                    var candidatosPorGrupo = _candidatos
                        .GroupBy(c => c.Grupo?.Nome ?? "Sem Grupo")
                        .OrderBy(g => g.Key.Contains("#") ? "zzz" : g.Key);
                    
                    foreach (var grupo in candidatosPorGrupo)
                    {
                        column.Item().EnsureSpace(110).Column(grupoSection =>
                        {
                            // Nome do grupo
                            if (!grupo.Key.Contains("#"))
                            {
                                grupoSection.Item().PaddingTop(10).Text(grupo.Key)
                                    .FontSize(14).Bold().FontColor(Colors.Blue.Darken2);

                                grupoSection.Item().PaddingBottom(5)
                                    .LineHorizontal(1).LineColor(Colors.Blue.Medium);
                            }

                            // Tabela de candidatos
                            grupoSection.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);  // Nome
                                    columns.RelativeColumn(2);  // Cidade
                                    columns.RelativeColumn(2);  // Telefone/Crachá
                                    if (!_imprimirCracha)
                                    {
                                        columns.RelativeColumn(2);  // Email
                                    }
                                });

                                table.Header(header =>
                                {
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
                                });

                                foreach (var candidato in grupo.OrderBy(c => c.Nome))
                                {
                                    var nomeExibicao = string.IsNullOrWhiteSpace(candidato.NomeCracha)
                                        ? candidato.Nome
                                        : $"{candidato.Nome} ({candidato.NomeCracha})";

                                    table.Cell().Border(1).Padding(3)
                                        .Text(nomeExibicao).FontSize(9);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(candidato.CandidatoCidade?.NomeCidade ?? "").FontSize(9);
                                    table.Cell().Border(1).Padding(3)
                                        .Text(_imprimirCracha ? (candidato.NomeCracha ?? "") : (candidato.Telefones ?? "")).FontSize(9);
                                    if (!_imprimirCracha)
                                    {
                                        table.Cell().Border(1).Padding(3)
                                            .Text(candidato.Email ?? "").FontSize(8);
                                    }
                                }

                            });

                            // Espaço entre grupos
                            grupoSection.Item().PaddingBottom(15);
                        });
                    }
                });
                
                page.Footer().Column(footer =>
                {
                    ComposeFooterMcc(footer);
                });
            });
        });
        
        return document.GeneratePdf();
    }

    private static List<Responsavel> GetResponsaveisCursilho(Cursilho? cursilho)
    {
        if (cursilho?.Responsaveis is not null && cursilho.Responsaveis.Any())
        {
            return cursilho.Responsaveis.ToList();
        }

        return new List<Responsavel>();
    }

    private void ComposeResponsaveisSection(ColumnDescriptor column, List<Responsavel> responsaveis)
    {
        if (!responsaveis.Any())
        {
            return;
        }

        var direcaoEspiritual = responsaveis
            .Where(r => r.TipoFuncao == TipoFuncao.DiretorEspiritual)
            .OrderBy(r => r.Nome)
            .ToList();

        var coordenadores = responsaveis
            .Where(r => r.TipoFuncao == TipoFuncao.Coordenador)
            .OrderBy(r => r.Equipe != Equipe.Vanguarda)
            .ThenBy(r => r.Nome)
            .ToList();

        var bases = responsaveis
            .Where(r => r.TipoFuncao == TipoFuncao.Base)
            .OrderBy(r => r.Equipe != Equipe.Vanguarda)
            .ThenBy(r => r.Nome)
            .ToList();

        var responsaveisVanguarda = responsaveis
            .Where(r => r.TipoFuncao is not TipoFuncao.DiretorEspiritual and not TipoFuncao.Coordenador and not TipoFuncao.Base)
            .Where(r => r.Equipe == Equipe.Vanguarda || r.Equipe == Equipe.AuxiliarVanguarda)
            .OrderBy(r => r.Nome)
            .ToList();

        var responsaveisRetaguarda = responsaveis
            .Where(r => r.TipoFuncao is not TipoFuncao.DiretorEspiritual and not TipoFuncao.Coordenador and not TipoFuncao.Base)
            .Where(r => r.Equipe == Equipe.Retaguarda || r.Equipe == Equipe.AuxiliarRetaguarda)
            .OrderBy(r => r.Nome)
            .ToList();

        var tituloCoordenadores = coordenadores.Any() && coordenadores.All(r => r.SexoPessoa == Sexo.Feminino)
            ? "Coordenadoras"
            : "Coordenadores";

        column.Item().PaddingTop(8).Column(section =>
        {
            AddResponsavelGrupo(section, "Direção Espiritual", direcaoEspiritual);
            AddResponsavelGrupo(section, tituloCoordenadores, coordenadores);
            AddResponsavelGrupo(section, "Bases", bases);
            AddResponsavelGrupo(section, "Responsáveis Vanguarda", responsaveisVanguarda);
            AddResponsavelGrupo(section, "Responsáveis Retaguarda", responsaveisRetaguarda);
        });

        column.Item().PaddingBottom(5);
    }

    private void AddResponsavelGrupo(ColumnDescriptor section, string titulo, List<Responsavel> grupo)
    {
        if (!grupo.Any())
        {
            return;
        }

        section.Item().EnsureSpace(110).Column(grupoSection =>
        {
            grupoSection.Item().PaddingTop(8).Text(titulo)
                .FontSize(14).Bold().FontColor(Colors.Blue.Darken2);

            grupoSection.Item().PaddingBottom(5)
                .LineHorizontal(1).LineColor(Colors.Blue.Medium);

            grupoSection.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);  // Nome
                    columns.RelativeColumn(2);  // Cidade
                    columns.RelativeColumn(2);  // Telefone/Crachá
                    if (!_imprimirCracha)
                    {
                        columns.RelativeColumn(2);  // Email
                    }
                });

                table.Header(header =>
                {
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
                });

                foreach (var responsavel in grupo)
                {
                    var nomeExibicao = string.IsNullOrWhiteSpace(responsavel.NomeCracha)
                        ? responsavel.Nome
                        : $"{responsavel.Nome} ({responsavel.NomeCracha})";

                    table.Cell().Border(1).Padding(3)
                        .Text(nomeExibicao).FontSize(9);
                    table.Cell().Border(1).Padding(3)
                        .Text(responsavel.Cidade?.NomeCidade ?? string.Empty).FontSize(9);
                    table.Cell().Border(1).Padding(3)
                        .Text(_imprimirCracha ? (responsavel.NomeCracha ?? string.Empty) : (responsavel.Telefones ?? string.Empty)).FontSize(9);
                    if (!_imprimirCracha)
                    {
                        table.Cell().Border(1).Padding(3)
                            .Text(responsavel.Email ?? string.Empty).FontSize(8);
                    }
                }

            });

            grupoSection.Item().PaddingBottom(8);
        });
    }
}