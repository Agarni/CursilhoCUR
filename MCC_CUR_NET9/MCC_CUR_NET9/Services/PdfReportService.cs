using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCC_CUR_NET9.Models;
using System.IO;
using Microsoft.EntityFrameworkCore;
using MCC_CUR_NET9.Data;

namespace MCC_CUR_NET9.Services;

public interface IPdfReportService
{
    byte[] GerarRelatorioCrachas(IEnumerable<CursilhistaDTO> cursilhistas);
    byte[] GerarRelatorioQuadrante(IEnumerable<Candidato> candidatos, bool modoPaisagem = false);
    byte[] GerarRelatorioGrupos(IEnumerable<Candidato> candidatos);
    byte[] GerarRelatorioCapaPastas(IEnumerable<CursilhistaDTO> responsaveis, string? imagemPath = null);
    byte[] GerarRelatorioCursilhistas(IEnumerable<Candidato> candidatos, bool imprimirCracha = false);
}

public class PdfReportService : IPdfReportService
{
    private readonly DBCursilho _context;

    static PdfReportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public PdfReportService(DBCursilho context)
    {
        _context = context;
    }

    public byte[] GerarRelatorioCrachas(IEnumerable<CursilhistaDTO> cursilhistas)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Text("CRACHÁS - CURSILHO DE CRISTANDADE")
                    .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        var gruposPorPagina = 8; // 8 crachás por página
                        var grupos = cursilhistas.Select((item, index) => new { item, index })
                                                .GroupBy(x => x.index / gruposPorPagina)
                                                .Select(g => g.Select(x => x.item));

                        foreach (var grupo in grupos)
                        {
                            column.Item().Row(row =>
                            {
                                foreach (var cursilhista in grupo.Take(2))
                                {
                                    row.RelativeItem().Border(1).Padding(10).Column(crachaColumn =>
                                    {
                                        crachaColumn.Item().AlignCenter()
                                            .Text("CURSILHO DE CRISTANDADE")
                                            .Bold().FontSize(12);

                                        crachaColumn.Item().PaddingTop(5).AlignCenter()
                                            .Text(cursilhista.NomeCracha ?? cursilhista.Nome)
                                            .Bold().FontSize(14).FontColor(Colors.Blue.Darken3);

                                        crachaColumn.Item().PaddingTop(3).AlignCenter()
                                            .Text(cursilhista.NomeCidade)
                                            .FontSize(10).FontColor(Colors.Blue.Darken1);

                                        if (!string.IsNullOrEmpty(cursilhista.DescricaoFuncao))
                                        {
                                            crachaColumn.Item().PaddingTop(2).AlignCenter()
                                                .Text(cursilhista.DescricaoFuncao)
                                                .FontSize(8).Italic();
                                        }
                                    });
                                }
                            });

                            column.Item().PaddingTop(10);
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GerarRelatorioQuadrante(IEnumerable<Candidato> candidatos, bool modoPaisagem = false)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                if (modoPaisagem)
                {
                    page.Size(PageSizes.A4.Landscape());
                }
                else
                {
                    page.Size(PageSizes.A4);
                }
                
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(column =>
                {
                    column.Item().AlignCenter()
                        .Text("QUADRANTE DE CURSILHISTAS")
                        .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                    var primeiroCandidate = candidatos.FirstOrDefault();
                    if (primeiroCandidate?.Cursilho != null)
                    {
                        column.Item().PaddingTop(5).AlignCenter()
                            .Text($"{primeiroCandidate.Cursilho.DataInicioCUR:dd} a {primeiroCandidate.Cursilho.DataFimCUR:dd} de {primeiroCandidate.Cursilho.DataFimCUR:MMMM} de {primeiroCandidate.Cursilho.DataFimCUR:yyyy}")
                            .FontSize(12);
                    }
                });

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Nome
                            columns.RelativeColumn(2); // Cidade
                            columns.RelativeColumn(1); // Telefone
                            columns.RelativeColumn(2); // Email
                            columns.RelativeColumn(2); // Grupo
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Nome").Bold();
                            header.Cell().Element(CellStyle).Text("Cidade").Bold();
                            header.Cell().Element(CellStyle).Text("Telefone").Bold();
                            header.Cell().Element(CellStyle).Text("Email").Bold();
                            header.Cell().Element(CellStyle).Text("Grupo").Bold();
                        });

                        foreach (var candidato in candidatos)
                        {
                            table.Cell().Element(CellStyle).Text(candidato.Nome);
                            table.Cell().Element(CellStyle).Text(candidato.CandidatoCidade?.NomeCidade ?? "");
                            table.Cell().Element(CellStyle).Text(candidato.Telefones ?? "");
                            table.Cell().Element(CellStyle).Text(candidato.Email ?? "");
                            table.Cell().Element(CellStyle).Text(candidato.Grupo?.Nome ?? "");
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();

        static IContainer CellStyle(IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
        }
    }

    public byte[] GerarRelatorioGrupos(IEnumerable<Candidato> candidatos)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape()); // Usar paisagem como no original
                page.Margin(1.5f, Unit.Centimetre); // Margens similares ao DevExpress
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(8).FontFamily(Fonts.Arial));

                page.Header().Height(120).Column(headerColumn =>
                {
                    // Logo e cabeçalho
                    headerColumn.Item().Row(headerRow =>
                    {
                        // Logo (se disponível)
                        headerRow.ConstantItem(100).Height(85).AlignLeft()
                            .Border(1).BorderColor(Colors.Grey.Lighten3)
                            .AlignCenter().AlignMiddle()
                            .Text("LOGO\nMCC")
                            .FontSize(10).Bold().FontColor(Colors.Grey.Medium);

                        // Título e informações
                        headerRow.RelativeItem().PaddingLeft(10).Column(titleColumn =>
                        {
                            var primeiroCandidato = candidatos.FirstOrDefault();
                            if (primeiroCandidato?.Cursilho != null)
                            {
                                titleColumn.Item().AlignCenter()
                                    .Text(primeiroCandidato.Cursilho.DescricaoCursilho ?? "CURSILHO DE CRISTANDADE")
                                    .FontSize(20).Bold().FontFamily(Fonts.Arial);

                                // Formatação da data no estilo do DevExpress
                                var dataInicio = primeiroCandidato.Cursilho.DataInicioCUR;
                                var dataFim = primeiroCandidato.Cursilho.DataFimCUR;
                                
                                var periodoTexto = $"{dataInicio.Day}" +
                                    (dataInicio.Month == dataFim.Month ? "" : $"/{dataInicio.Month:00}") +
                                    $" a {dataFim.Day} de {dataFim:MMMM} de {dataFim.Year}";

                                titleColumn.Item().PaddingTop(5).AlignCenter()
                                    .Text(periodoTexto)
                                    .FontSize(14).Bold().FontFamily(Fonts.Arial);

                                titleColumn.Item().PaddingTop(3).AlignCenter()
                                    .Text("DIOCESE DE JABOTICABAL/SP")
                                    .FontSize(14).Bold().FontFamily(Fonts.Arial);
                            }
                        });
                    });

                    // Cabeçalho da tabela
                    headerColumn.Item().PaddingTop(10).Table(headerTable =>
                    {
                        headerTable.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(220); // Nome - reduzido de 278 para 220
                            columns.ConstantColumn(85);  // Est.Civil - reduzido de 105 para 85
                            columns.ConstantColumn(45);  // Idade - reduzido de 51 para 45
                            columns.ConstantColumn(130); // Escolaridade - reduzido de 166 para 130
                            columns.ConstantColumn(150); // Cidade - reduzido de 191 para 150
                            columns.RelativeColumn();    // Profissão - Total fixo agora: 630
                        });

                        headerTable.Header(header =>
                        {
                            header.Cell().Element(HeaderCellStyle).Text("Nome").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Est.Civil").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Idade").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Escolaridade").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Cidade").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Profissão").Bold();
                        });
                    });
                });

                page.Content().Column(contentColumn =>
                {
                    var gruposAgrupados = candidatos
                        .Where(c => c.Grupo != null)
                        .GroupBy(c => c.Grupo!)
                        .OrderBy(g => g.Key.Nome);

                    foreach (var grupoInfo in gruposAgrupados)
                    {
                        var grupo = grupoInfo.Key;
                        var candidatosDoGrupo = grupoInfo.OrderBy(c => c.Nome).ToList();

                        // Cabeçalho do grupo
                        contentColumn.Item().Table(groupTable =>
                        {
                            groupTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                            });

                            groupTable.Cell()
                                .Element(GroupHeaderStyle)
                                .Text(GetTextoGrupoComResponsaveis(grupo))
                                .Bold().Italic().FontSize(8).FontFamily(Fonts.Arial);
                        });

                        // Dados dos candidatos
                        contentColumn.Item().Table(dataTable =>
                        {
                            dataTable.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(220); // Nome - mesmo valor do header
                                columns.ConstantColumn(85);  // Est.Civil - mesmo valor do header
                                columns.ConstantColumn(45);  // Idade - mesmo valor do header
                                columns.ConstantColumn(130); // Escolaridade - mesmo valor do header
                                columns.ConstantColumn(150); // Cidade - mesmo valor do header
                                columns.RelativeColumn();    // Profissão - mesmo valor do header
                            });

                            foreach (var candidato in candidatosDoGrupo)
                            {
                                dataTable.Cell().Element(DataCellStyle).Text(candidato.Nome);
                                dataTable.Cell().Element(DataCellStyle).AlignCenter().Text(GetEstadoCivilTexto(candidato.EstadoCivil));
                                dataTable.Cell().Element(DataCellStyle).AlignCenter().Text(candidato.Idade?.ToString() ?? "");
                                dataTable.Cell().Element(DataCellStyle).AlignCenter().Text(GetEscolaridadeTexto(candidato.Escolaridade));
                                dataTable.Cell().Element(DataCellStyle).Text(candidato.CandidatoCidade?.NomeCidade ?? "");
                                dataTable.Cell().Element(DataCellStyle).Text(candidato.Profissao ?? "");
                            }
                        });

                        // Linha separadora entre grupos
                        contentColumn.Item().PaddingTop(10)
                            .LineHorizontal(1).LineColor(Colors.Black);
                    }
                });

                page.Footer().Height(28).Column(footerColumn =>
                {
                    footerColumn.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    
                    footerColumn.Item().PaddingTop(4).Row(footerRow =>
                    {
                        footerRow.RelativeItem().AlignCenter()
                            .Text("Movimento de Cursilhos de Cristandade - MCC - Diocese de Jaboticabal")
                            .FontSize(8).Bold().Italic().FontFamily(Fonts.Arial);

                        footerRow.ConstantItem(100).AlignRight()
                            .DefaultTextStyle(x => x.FontSize(8))
                            .Text(pageText =>
                            {
                                pageText.Span("Página ");
                                pageText.CurrentPageNumber();
                                pageText.Span(" de ");
                                pageText.TotalPages();
                            });
                    });
                });
            });
        });

        return document.GeneratePdf();

        static IContainer HeaderCellStyle(IContainer container)
        {
            return container
                .Border(1).BorderColor(Colors.Black)
                .Background(Colors.Grey.Lighten4)
                .PaddingVertical(5)
                .PaddingHorizontal(2)
                .AlignCenter().AlignMiddle();
        }

        static IContainer GroupHeaderStyle(IContainer container)
        {
            return container
                .Border(1).BorderColor(Colors.Black)
                .Background(Colors.Grey.Lighten3)
                .PaddingVertical(5)
                .PaddingHorizontal(2)
                .AlignLeft().AlignMiddle();
        }

        static IContainer DataCellStyle(IContainer container)
        {
            return container
                .BorderLeft(1).BorderRight(1).BorderBottom(1)
                .BorderColor(Colors.Black)
                .PaddingVertical(3)
                .PaddingHorizontal(2)
                .AlignLeft().AlignMiddle();
        }
    }

    public byte[] GerarRelatorioCursilhistas(IEnumerable<Candidato> candidatos, bool imprimirCracha = false)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre); // Margens similares ao DevExpress
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                page.Header().Height(89).Column(headerColumn =>
                {
                    // Logo e cabeçalho principal
                    headerColumn.Item().Row(headerRow =>
                    {
                        // Logo (similar ao xrPictureBox1)
                        headerRow.ConstantItem(103.88f).Height(85.32f)
                            .Border(1).BorderColor(Colors.Grey.Lighten3)
                            .AlignCenter().AlignMiddle()
                            .Text("LOGO\nMCC")
                            .FontSize(12).Bold().FontColor(Colors.Grey.Medium);

                        // Título e informações
                        headerRow.RelativeItem().PaddingLeft(5.88f).Column(titleColumn =>
                        {
                            var primeiroCandidato = candidatos.FirstOrDefault();
                            if (primeiroCandidato?.Cursilho != null)
                            {
                                // Título principal (xrLabel3)
                                titleColumn.Item().AlignCenter()
                                    .Text(primeiroCandidato.Cursilho.DescricaoCursilho ?? "CURSILHO DE CRISTANDADE")
                                    .FontSize(20).Bold().FontFamily(Fonts.Trebuchet);

                                // Período (xrlblPeriodo)
                                var dataInicio = primeiroCandidato.Cursilho.DataInicioCUR;
                                var dataFim = primeiroCandidato.Cursilho.DataFimCUR;
                                
                                var periodoTexto = $"{dataInicio.Day}" +
                                    (dataInicio.Month == dataFim.Month ? "" : $"/{dataInicio.Month:00}") +
                                    $" a {dataFim.Day} de {dataFim:MMMM} de {dataFim.Year}";

                                titleColumn.Item().PaddingTop(0).AlignCenter()
                                    .Text(periodoTexto)
                                    .FontSize(14).Bold().FontFamily(Fonts.Trebuchet);

                                // Diocese (xrLabel11)
                                titleColumn.Item().PaddingTop(0).AlignCenter()
                                    .Text("DIOCESE DE JABOTICABAL/SP")
                                    .FontSize(14).Bold().FontFamily(Fonts.Trebuchet);
                            }
                        });
                    });
                });

                page.Content().Column(contentColumn =>
                {
                    // Cabeçalho da tabela (pageHeaderBand1)
                    contentColumn.Item().Table(headerTable =>
                    {
                        headerTable.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(220.01f); // Nome/Grupos (xrLabel2)
                            columns.ConstantColumn(105f);    // Cidade (xrLabel6)
                            columns.ConstantColumn(106.3f);  // Telefone/Crachá (xrlTitTelefoneCracha)
                            columns.ConstantColumn(45f);     // Aniv. (xrLabel7)
                            columns.RelativeColumn();        // E-mail (xrlTitEmail)
                        });

                        // Linha superior
                        headerTable.Cell().ColumnSpan(5)
                            .LineHorizontal(1).LineColor(Colors.Black);

                        // Cabeçalhos das colunas
                        headerTable.Cell().Element(HeaderCellStyle)
                            .Text("Nome / Grupos").Bold().FontSize(8).FontFamily(Fonts.Arial);
                        headerTable.Cell().Element(HeaderCellStyle)
                            .Text("Cidade").Bold().FontSize(8).FontFamily(Fonts.Arial);
                        headerTable.Cell().Element(HeaderCellStyle)
                            .Text(imprimirCracha ? "Crachá" : "Telefone").Bold().FontSize(8).FontFamily(Fonts.Arial);
                        headerTable.Cell().Element(HeaderCellStyle)
                            .Text("Aniv.").Bold().FontSize(8).FontFamily(Fonts.Arial);
                        
                        if (!imprimirCracha)
                        {
                            headerTable.Cell().Element(HeaderCellStyle)
                                .Text("E-mail").Bold().FontSize(8).FontFamily(Fonts.Arial);
                        }
                        else
                        {
                            headerTable.Cell(); // Célula vazia quando imprimindo crachá
                        }

                        // Linha inferior
                        headerTable.Cell().ColumnSpan(5)
                            .LineHorizontal(1).LineColor(Colors.Black);
                    });

                    // Dados agrupados por grupo (groupHeaderBand1 + Detail)
                    var gruposAgrupados = candidatos
                        .Where(c => c.Grupo != null)
                        .GroupBy(c => c.Grupo!)
                        .OrderBy(g => g.Key.GrupoId);

                    foreach (var grupoInfo in gruposAgrupados)
                    {
                        var grupo = grupoInfo.Key;
                        var candidatosDoGrupo = grupoInfo.OrderBy(c => c.Nome).ToList();

                        // Cabeçalho do grupo (xrTable1)
                        contentColumn.Item().Table(groupTable =>
                        {
                            groupTable.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                            });

                            groupTable.Cell()
                                .Background(Colors.Grey.Lighten2)
                                .Border(1).BorderColor(Colors.Black)
                                .PaddingVertical(5).PaddingHorizontal(2)
                                .Text(GetTextoGrupoComResponsaveis(grupo))
                                .Bold().Italic().FontSize(8).FontFamily(Fonts.Trebuchet);
                        });

                        // Dados dos candidatos (Detail)
                        contentColumn.Item().Table(dataTable =>
                        {
                            dataTable.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(220.01f); // Nome
                                columns.ConstantColumn(105f);    // Cidade
                                columns.ConstantColumn(106.3f);  // Telefone/Crachá
                                columns.ConstantColumn(45f);     // Aniversário
                                columns.RelativeColumn();        // E-mail
                            });

                            foreach (var candidato in candidatosDoGrupo)
                            {
                                // Nome (xrLabel16)
                                dataTable.Cell().Element(DataCellStyle)
                                    .Text(candidato.Nome)
                                    .FontSize(8).FontFamily(Fonts.Trebuchet);

                                // Cidade (xrLabel4)
                                dataTable.Cell().Element(DataCellStyle)
                                    .Text(candidato.CandidatoCidade?.NomeCidade ?? "")
                                    .FontSize(8).FontFamily(Fonts.Trebuchet);

                                // Telefone ou Crachá (xrlTelefoneCracha)
                                dataTable.Cell().Element(DataCellStyle).AlignCenter()
                                    .Text(imprimirCracha ? (candidato.NomeCracha ?? "") : (candidato.Telefones ?? ""))
                                    .FontSize(8).FontFamily(Fonts.Trebuchet);

                                // Aniversário (xrLabel8)
                                dataTable.Cell().Element(DataCellStyle).AlignCenter()
                                    .Text(candidato.DataNascimento?.ToString("dd/MMM") ?? "")
                                    .FontSize(8).FontFamily(Fonts.Trebuchet);

                                // E-mail (xrlEmail) - só aparece quando não é impressão de crachá
                                if (!imprimirCracha)
                                {
                                    dataTable.Cell().Element(DataCellStyle)
                                        .Text(candidato.Email ?? "")
                                        .FontSize(8).FontFamily(Fonts.Trebuchet);
                                }
                                else
                                {
                                    dataTable.Cell(); // Célula vazia
                                }
                            }
                        });
                    }
                });

                // Rodapé (pageFooterBand1)
                page.Footer().Height(28).Column(footerColumn =>
                {
                    // Linha superior (xrLine3)
                    footerColumn.Item()
                        .LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    
                    // Texto do rodapé (xrLabel1)
                    footerColumn.Item().PaddingTop(4).Row(footerRow =>
                    {
                        footerRow.RelativeItem().AlignRight()
                            .Text("Movimento de Cursilhos de Cristandade - MCC - Diocese de Jaboticabal")
                            .FontSize(8).Bold().Italic().FontFamily(Fonts.Trebuchet);
                    });
                });
            });
        });

        return document.GeneratePdf();

        static IContainer HeaderCellStyle(IContainer container)
        {
            return container
                .PaddingVertical(3.88f)
                .PaddingHorizontal(2)
                .AlignMiddle();
        }

        static IContainer DataCellStyle(IContainer container)
        {
            return container
                .BorderLeft(1).BorderRight(1).BorderBottom(1)
                .BorderColor(Colors.Black)
                .PaddingVertical(0)
                .PaddingHorizontal(2)
                .AlignMiddle()
                .Height(20);
        }
    }

    private string GetTextoGrupoComResponsaveis(Grupo grupo)
    {
        var textoGrupo = grupo.Nome;

        if (!grupo.Nome.Contains("#"))
        {
            // Buscar responsáveis do grupo
            var responsaveisLider = _context.Responsaveis
                .Where(r => r.GrupoId == grupo.GrupoId && r.EhResponsavelGrupo)
                .ToList();

            if (responsaveisLider.Any())
            {
                var tituloResponsavel = responsaveisLider.Count > 1 ? "Responsáveis" : "Responsável";
                var nomesResponsaveis = string.Join("/", responsaveisLider.Select(r => r.NomeCracha));
                textoGrupo += $"         {tituloResponsavel}: {nomesResponsaveis}";
            }

            var auxiliares = _context.Responsaveis
                .Where(r => r.GrupoId == grupo.GrupoId && !r.EhResponsavelGrupo)
                .ToList();

            if (auxiliares.Any())
            {
                var tituloAuxiliar = auxiliares.Count > 1 ? "Auxiliares" : "Auxiliar";
                var nomesAuxiliares = string.Join("/", auxiliares.Select(r => r.NomeCracha));
                textoGrupo += $"  -  {tituloAuxiliar}: {nomesAuxiliares}";
            }
        }

        return textoGrupo;
    }

    private static string GetEstadoCivilTexto(EstadoCivil estadoCivil)
    {
        return estadoCivil switch
        {
            EstadoCivil.Solteiro => "Solteiro",
            EstadoCivil.Casado => "Casado",
            EstadoCivil.Separado => "Separado",
            EstadoCivil.Viuvo => "Viúvo",
            EstadoCivil.SegundaUniao => "2ª União",
            _ => ""
        };
    }

    private static string GetEscolaridadeTexto(NivelEscolaridade escolaridade)
    {
        return escolaridade switch
        {
            NivelEscolaridade.FundamentalIncompleto => "Fund. Incompleto",
            NivelEscolaridade.FundamentalCompleto => "Fund. Completo",
            NivelEscolaridade.MedioIncompleto => "Médio Incompleto",
            NivelEscolaridade.MedioCompleto => "Médio Completo",
            NivelEscolaridade.SuperiorIncompleto => "Sup. Incompleto",
            NivelEscolaridade.SuperiorCompleto => "Sup. Completo",
            NivelEscolaridade.PosGraduacao => "Pós-Graduação",
            _ => ""
        };
    }

    public byte[] GerarRelatorioCapaPastas(IEnumerable<CursilhistaDTO> responsaveis, string? imagemPath = null)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);

                page.Content().Column(column =>
                {
                    var primeiro = responsaveis.FirstOrDefault();
                    if (primeiro != null)
                    {
                        column.Item().AlignCenter().PaddingBottom(20)
                            .Text(primeiro.CursilhoRealizado.ToUpper())
                            .Bold().FontSize(20);
                    }

                    if (!string.IsNullOrEmpty(imagemPath) && File.Exists(imagemPath))
                    {
                        column.Item().AlignCenter().PaddingBottom(20)
                            .Image(imagemPath).FitArea();
                    }

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        var responsaveisArray = responsaveis.ToArray();
                        for (int i = 0; i < responsaveisArray.Length; i += 2)
                        {
                            table.Cell().Element(PastaStyle).Text(responsaveisArray[i].NomeCracha ?? "");
                            
                            if (i + 1 < responsaveisArray.Length)
                            {
                                table.Cell().Element(PastaStyle).Text(responsaveisArray[i + 1].NomeCracha ?? "");
                            }
                            else
                            {
                                table.Cell().Element(PastaStyle).Text("");
                            }
                        }
                    });
                });
            });
        });

        return document.GeneratePdf();

        static IContainer PastaStyle(IContainer container)
        {
            return container.Border(2).BorderColor(Colors.Black)
                          .Padding(20).AlignCenter().Height(100)
                          .DefaultTextStyle(x => x.FontSize(14).Bold());
        }
    }
}