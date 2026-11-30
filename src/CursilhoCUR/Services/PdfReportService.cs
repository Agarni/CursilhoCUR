using CursilhoCUR.Models;
using CursilhoCUR.Reports;
using QuestPDF.Infrastructure;

namespace CursilhoCUR.Services;

public interface IPdfReportService
{
    byte[] GerarCrachas(List<Candidato> candidatos, string corNome = "#2196F3", string corCidade = "#4CAF50", bool imprimeCandidatos = true);
    byte[] GerarCrachasResponsaveis(List<Responsavel> responsaveis, string corNome, string corCidade);
    byte[] GerarCrachasPersonalizados(List<Candidato> candidatos, ConfiguracaoImpressao configuracao);
    byte[] GerarCrachasResponsaveisPersonalizados(List<Responsavel> responsaveis, ConfiguracaoImpressao configuracao);
    byte[] GerarCapasResponsaveis(Cursilho cursilho, List<Responsavel> responsaveis, ConfiguracaoImpressao configuracao);
    byte[] GerarCapaQuadrante(Cursilho cursilho, ConfiguracaoImpressao configuracao);
    byte[] GerarListaCursilhistas(List<Candidato> candidatos, bool imprimirCracha = false);
    byte[] GerarQuadrantePaisagem(List<Candidato> candidatos, bool imprimirCracha = false);
    byte[] GerarRelatorioGrupos(List<Candidato> candidatos);
    byte[] GerarCapasPastas(List<Candidato> candidatos, string? imagemPath = null);
    byte[] GerarRelatorioQuartos(List<Candidato> candidatos, List<Responsavel> responsaveis);
    byte[] GerarRelatorioQuartosPorPagina(List<Candidato> candidatos, List<Responsavel> responsaveis);
    byte[] GerarRelatorioFinanceiro(List<Candidato> candidatos);
    byte[] GerarListaCursilhistasSimples(List<Candidato> candidatos, bool ordenarPorCidadeENome = false);
}

public class PdfReportService : IPdfReportService
{
    public PdfReportService()
    {
        // Configurar licença do QuestPDF (Community License)
        QuestPDF.Settings.License = LicenseType.Community;
    }
    
    public byte[] GerarCrachas(List<Candidato> candidatos, string corNome = "#2196F3", string corCidade = "#4CAF50", bool imprimeCandidatos = true)
    {
        var report = new CrachasReport(candidatos, corNome, corCidade, imprimeCandidatos);
        return report.GeneratePDF();
    }
    
    public byte[] GerarCrachasResponsaveis(List<Responsavel> responsaveis, string corNome, string corCidade)
    {
        var pessoas = responsaveis.Select(r => new Candidato
        {
            Nome = r.Nome, NomeCracha = r.NomeCracha, CandidatoCidade = r.Cidade,
            Grupo = r.Grupo, Cursilho = r.Cursilho
        }).ToList();
        return new CrachasReport(pessoas, corNome, corCidade, false).GeneratePDF();
    }

    public byte[] GerarCrachasPersonalizados(List<Candidato> candidatos, ConfiguracaoImpressao configuracao) =>
        new CrachasReport(candidatos, configuracao: configuracao).GeneratePDF();

    public byte[] GerarCrachasResponsaveisPersonalizados(List<Responsavel> responsaveis, ConfiguracaoImpressao configuracao)
    {
        var pessoas = responsaveis.Select(r => new Candidato { Nome = r.Nome, NomeCracha = r.NomeCracha, CandidatoCidade = r.Cidade, Grupo = r.Grupo, Cursilho = r.Cursilho }).ToList();
        return new CrachasReport(pessoas, configuracao: configuracao).GeneratePDF();
    }

    public byte[] GerarCapasResponsaveis(Cursilho cursilho, List<Responsavel> responsaveis, ConfiguracaoImpressao configuracao) => CapasPersonalizadasReport.Responsaveis(cursilho, responsaveis, configuracao);
    public byte[] GerarCapaQuadrante(Cursilho cursilho, ConfiguracaoImpressao configuracao) => CapasPersonalizadasReport.Quadrante(cursilho, configuracao);

    public byte[] GerarListaCursilhistas(List<Candidato> candidatos, bool imprimirCracha = false)
    {
        var report = new CursilhistasReport(candidatos, imprimirCracha);
        return report.GeneratePDF();
    }
    
    public byte[] GerarQuadrantePaisagem(List<Candidato> candidatos, bool imprimirCracha = false)
    {
        var report = new CursilhistasPaisagemReport(candidatos, imprimirCracha);
        return report.GeneratePDF();
    }
    
    public byte[] GerarRelatorioGrupos(List<Candidato> candidatos)
    {
        var report = new GruposReport(candidatos);
        return report.GeneratePDF();
    }
    
    public byte[] GerarCapasPastas(List<Candidato> candidatos, string? imagemPath = null)
    {
        var report = new CapaPastasReport(candidatos, imagemPath);
        return report.GeneratePDF();
    }

    public byte[] GerarRelatorioQuartos(List<Candidato> candidatos, List<Responsavel> responsaveis)
    {
        var report = new QuartosReport(candidatos, responsaveis);
        return report.GeneratePDF();
    }

    public byte[] GerarRelatorioQuartosPorPagina(List<Candidato> candidatos, List<Responsavel> responsaveis)
    {
        var report = new QuartosPorPaginaReport(candidatos, responsaveis);
        return report.GeneratePDF();
    }

    public byte[] GerarRelatorioFinanceiro(List<Candidato> candidatos)
    {
        var report = new FinanceiroReport(candidatos);
        return report.GeneratePDF();
    }

    public byte[] GerarListaCursilhistasSimples(List<Candidato> candidatos, bool ordenarPorCidadeENome = false)
    {
        var report = new CursilhistasListaSimplesReport(candidatos, ordenarPorCidadeENome);
        return report.GeneratePDF();
    }
}