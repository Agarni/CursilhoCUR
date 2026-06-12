using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class FunctionalImpressaoCrachasViewModel : BaseImpressaoViewModel
{
    [ObservableProperty]
    private bool imprimeCandidatos = true;

    [ObservableProperty]
    private bool imprimeResponsaveis;

    [ObservableProperty]
    private string corNome = "#2196F3";

    [ObservableProperty]
    private string corCidade = "#4CAF50";

    [ObservableProperty]
    private string arquivoImagem = string.Empty;

    partial void OnImprimeCandidatosChanged(bool value)
    {
        if (value)
        {
            ImprimeResponsaveis = false;
            Debug.WriteLine("Modo selecionado: Crachás de Candidatos");
        }
    }

    partial void OnImprimeResponsaveisChanged(bool value)
    {
        if (value)
        {
            ImprimeCandidatos = false;
            Debug.WriteLine("Modo selecionado: Crachás de Responsáveis");
        }
    }

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        try
        {
            var tipo = ImprimeCandidatos ? "Candidatos" : "Responsáveis";

            Debug.WriteLine($"=== INICIANDO IMPRESSÃO DE CRACHÁS ({tipo}) ===");
            ShowNotification("Processando", $"Gerando crachás de {tipo}...");

            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                ShowNotification("Aviso", "Nenhum candidato encontrado para o cursilho selecionado.");
                return;
            }

            byte[] pdfBytes = PdfService.GerarCrachas(candidatos, CorNome, CorCidade, ImprimeCandidatos);

            var fileName = $"Crachas_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            await ExportService.ExportAndOpenAsync(pdfBytes, fileName);

            ShowNotification("Concluído", $"Crachás de {tipo} gerados e abertos com sucesso!");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ERRO ao gerar crachás: {ex.Message}");
            ShowNotification("Erro", $"Falha ao gerar crachás: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        try
        {
            Debug.WriteLine("=== INICIANDO GERAÇÃO DE CAPAS ===");

            if (string.IsNullOrEmpty(ArquivoImagem))
            {
                ShowNotification("Informação", "Usando layout padrão (sem imagem personalizada)");
            }
            else if (!ArquivoImagem.Contains("Exemplo") && !File.Exists(ArquivoImagem))
            {
                ShowNotification("Erro", "Arquivo de imagem não encontrado!");
                return;
            }

            ShowNotification("Processando", "Gerando capas de pastas...");

            var candidatos = await LoadCandidatosDoBancoAsync();

            string? imagemPath = !string.IsNullOrEmpty(ArquivoImagem) && File.Exists(ArquivoImagem) ? ArquivoImagem : null;
            byte[] pdfBytes = PdfService.GerarCapasPastas(candidatos, imagemPath);

            var fileName = $"Capas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            await ExportService.ExportAndOpenAsync(pdfBytes, fileName);

            ShowNotification("Concluído", "Capas de pastas geradas e abertas com sucesso!");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ERRO ao gerar capas: {ex.Message}");
            ShowNotification("Erro", $"Falha ao gerar capas: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        try
        {
            ShowNotification("Processando", "Selecionando arquivo...");

            await Task.Delay(800);

            ArquivoImagem = @"C:\Exemplo\logo_mcc_cursilho_2024.png";

            ShowNotification("Arquivo Selecionado", "Arquivo de exemplo configurado! Funcionalidade de seleção real em desenvolvimento.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"ERRO na seleção de arquivo: {ex.Message}");
            ShowNotification("Erro", $"Falha na seleção: {ex.Message}");
        }
    }
}
