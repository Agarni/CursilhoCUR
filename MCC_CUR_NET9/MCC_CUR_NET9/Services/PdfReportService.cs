using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Reports;
using QuestPDF.Infrastructure;

namespace MCC_CUR_NET9.Services;

public interface IPdfReportService
{
    byte[] GerarCrachas(List<Candidato> candidatos, string corNome = "#2196F3", string corCidade = "#4CAF50", bool imprimeCandidatos = true);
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