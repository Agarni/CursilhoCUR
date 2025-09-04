using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImpressoesViewModel : ObservableObject
{
    private readonly IDataService _dataService;
    private readonly IPdfReportService _pdfReportService;

    [ObservableProperty]
    private bool quadranteNormal = true;

    [ObservableProperty]
    private bool quadranteCapas = false;

    [ObservableProperty]
    private bool quadrantePaisagem = false;

    [ObservableProperty]
    private bool quadranteGrupos = false;

    [ObservableProperty]
    private bool cursilhistasNormal = true;

    [ObservableProperty]
    private bool cursilhistasCracha = false;

    public ImpressoesViewModel(IDataService dataService, IPdfReportService pdfReportService)
    {
        _dataService = dataService;
        _pdfReportService = pdfReportService;
    }

    [RelayCommand]
    private async Task ImprimirQuadranteAsync()
    {
        try
        {
            if (QuadranteGrupos)
            {
                await ImprimirGruposAsync();
                return;
            }

            if (QuadranteCapas)
            {
                // TODO: Implementar impressão de capas
                return;
            }

            var candidatos = await PrepararDadosQuadranteAsync();

            var pdfBytes = _pdfReportService.GerarRelatorioQuadrante(candidatos, QuadrantePaisagem);

            await SalvarEAbrirPdfAsync(pdfBytes, "Quadrante");
        }
        catch (Exception ex)
        {
            // TODO: Implementar logging e tratamento de erro
            throw;
        }
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        try
        {
            var candidatos = await _dataService.GetCandidatosComIncludesAsync(GetCurrentCursilhoId());

            var pdfBytes = _pdfReportService.GerarRelatorioCursilhistas(candidatos, CursilhistasCracha);

            await SalvarEAbrirPdfAsync(pdfBytes, CursilhistasCracha ? "Cursilhistas_Cracha" : "Cursilhistas");
        }
        catch (Exception ex)
        {
            // TODO: Implementar logging e tratamento de erro
            throw;
        }
    }

    private async Task ImprimirGruposAsync()
    {
        try
        {
            var candidatos = await _dataService.GetCandidatosParaGruposAsync(GetCurrentCursilhoId());

            var pdfBytes = _pdfReportService.GerarRelatorioGrupos(candidatos);

            await SalvarEAbrirPdfAsync(pdfBytes, "Grupos");
        }
        catch (Exception ex)
        {
            // TODO: Implementar logging e tratamento de erro
            throw;
        }
    }

    private async Task<List<Candidato>> PrepararDadosQuadranteAsync()
    {
        var candidatos = new List<Candidato>();

        // TODO: Implementar lógica para carregar responsáveis como no projeto original
        // Por enquanto, carregamos apenas candidatos
        var candidatosDb = await _dataService.GetCandidatosComIncludesAsync(GetCurrentCursilhoId());
        candidatos.AddRange(candidatosDb);

        return candidatos;
    }

    private async Task SalvarEAbrirPdfAsync(byte[] pdfBytes, string nomeArquivo)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"{nomeArquivo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        await File.WriteAllBytesAsync(tempPath, pdfBytes);

        // Abrir o PDF com o visualizador padrão
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = tempPath,
            UseShellExecute = true
        });
    }

    private int GetCurrentCursilhoId()
    {
        // TODO: Implementar lógica para obter o ID do cursilho atual
        return 1;
    }
}