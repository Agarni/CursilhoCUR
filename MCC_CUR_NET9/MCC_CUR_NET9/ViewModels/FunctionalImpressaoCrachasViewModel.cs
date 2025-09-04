using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace MCC_CUR_NET9.ViewModels;

public partial class FunctionalImpressaoCrachasViewModel : ObservableObject
{
    [ObservableProperty]
    private bool imprimeCandidatos = true;

    [ObservableProperty]
    private bool imprimeResponsaveis = false;

    [ObservableProperty]
    private string corNome = "#2196F3";

    [ObservableProperty]
    private string corCidade = "#4CAF50";

    [ObservableProperty]
    private string arquivoImagem = string.Empty;

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        var tipo = ImprimeCandidatos ? "Candidatos" : "Responsáveis";
        
        // Simular processamento
        await Task.Delay(1000);
        
        Debug.WriteLine($"? Crachás de {tipo} gerados com sucesso!");
        ShowNotification("Crachás", $"Crachás de {tipo} gerados com cores: Nome={CorNome}, Cidade={CorCidade}");
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        if (string.IsNullOrEmpty(ArquivoImagem))
        {
            ShowNotification("Atenção", "Selecione um arquivo de imagem primeiro!");
            return;
        }
        
        // Simular processamento
        await Task.Delay(1000);
        
        Debug.WriteLine($"? Capas geradas com imagem: {ArquivoImagem}");
        ShowNotification("Capas", "Capas de pastas geradas com sucesso!");
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        // Simular seleção de arquivo
        await Task.Delay(500);
        
        ArquivoImagem = @"C:\Exemplo\logo_mcc.png";
        
        Debug.WriteLine("?? Arquivo selecionado (simulado)");
        ShowNotification("Arquivo", "Arquivo de exemplo selecionado! Seletor de arquivo será implementado.");
    }

    private void ShowNotification(string title, string message)
    {
        Debug.WriteLine($"[{title}] {message}");
        // TODO: Implementar dialog visual quando UI estiver estável
    }
}