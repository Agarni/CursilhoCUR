using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using System.Collections.ObjectModel;
using System.Windows.Media;
using Microsoft.Win32;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImpressaoCrachasViewModel : ObservableObject
{
    private readonly IDataService _dataService;
    private readonly IPdfReportService _pdfReportService;

    [ObservableProperty]
    private bool imprimeCandidatos = true;

    [ObservableProperty]
    private bool imprimeResponsaveis = false;

    [ObservableProperty]
    private Color corNome = Colors.Black;

    [ObservableProperty]
    private Color corCidade = Colors.Navy;

    [ObservableProperty]
    private string? arquivoImagem;

    public ImpressaoCrachasViewModel(IDataService dataService, IPdfReportService pdfReportService)
    {
        _dataService = dataService;
        _pdfReportService = pdfReportService;
    }

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        try
        {
            var cursilhistas = await _dataService.GetCursilhistasAsync(ImprimeCandidatos, ImprimeResponsaveis);

            if (!cursilhistas.Any())
            {
                // TODO: Implementar message box service
                return;
            }

            var pdfBytes = _pdfReportService.GerarRelatorioCrachas(
                cursilhistas.OrderBy(x => x.NomeCidade).ThenBy(x => x.NomeCracha)
            );

            await SalvarEAbrirPdfAsync(pdfBytes, "Crachas");
        }
        catch (Exception ex)
        {
            // TODO: Implementar logging e tratamento de erro
            throw;
        }
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        try
        {
            if (!string.IsNullOrEmpty(ArquivoImagem) && !File.Exists(ArquivoImagem))
            {
                // TODO: Implementar message box service
                return;
            }

            var lstResponsaveis = await _dataService.GetResponsaveisAsync(TipoListaResponsaveis.Vanguarda);

            if (!lstResponsaveis.Any())
            {
                // TODO: Implementar message box service
                return;
            }

            // Adicionar auxiliares extras
            lstResponsaveis.AddRange(new List<CursilhistaDTO>
            {
                new() { NomeCracha = "Auxiliar", NomeCidade = "Diocese de Jaboticabal" },
                new() { NomeCracha = "Auxiliar", NomeCidade = "Diocese de Jaboticabal" }
            });

            var responsaveisOrdenados = lstResponsaveis
                .OrderBy(x => x.EquipeFuncional)
                .ThenBy(x => x.DescricaoFuncao)
                .ToList();

            var pdfBytes = _pdfReportService.GerarRelatorioCapaPastas(responsaveisOrdenados, ArquivoImagem);

            await SalvarEAbrirPdfAsync(pdfBytes, "CapaPastas");
        }
        catch (Exception ex)
        {
            // TODO: Implementar logging e tratamento de erro
            throw;
        }
    }

    [RelayCommand]
    private void LocalizarArquivo()
    {
        var openFileDialog = new OpenFileDialog
        {
            Title = "Selecione o arquivo de imagem",
            Filter = "Arquivos JPEG (*.jpg)|*.jpg;*.jpeg|Arquivos PNG (*.png)|*.png|Todos arquivos (*.*)|*.*",
            RestoreDirectory = true
        };

        if (openFileDialog.ShowDialog() == true)
        {
            ArquivoImagem = openFileDialog.FileName;
        }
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
}