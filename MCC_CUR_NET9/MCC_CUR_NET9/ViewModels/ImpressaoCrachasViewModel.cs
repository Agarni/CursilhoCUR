using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImpressaoCrachasViewModel : ObservableObject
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
        var tipo = ImprimeCandidatos ? "Candidatos" : "Responsáveis";
        
        // Debug detalhado
        Debug.WriteLine("=== INICIANDO IMPRESSÃO DE CRACHÁS ===");
        Debug.WriteLine($"Tipo: {tipo}");
        Debug.WriteLine($"Cor Nome: {CorNome}");
        Debug.WriteLine($"Cor Cidade: {CorCidade}");
        Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simular processamento
        Debug.WriteLine($"Carregando dados de {tipo.ToLower()}...");
        await Task.Delay(700);
        
        Debug.WriteLine("Aplicando configurações de cores...");
        await Task.Delay(500);
        
        Debug.WriteLine("Gerando layout dos crachás...");
        await Task.Delay(1000);
        
        Debug.WriteLine("Criando arquivo PDF...");
        await Task.Delay(800);
        
        // Resultado
        Debug.WriteLine($"? SUCESSO: Crachás de {tipo} gerados!");
        Debug.WriteLine($"?? Cores aplicadas - Nome: {CorNome}, Cidade: {CorCidade}");
        Debug.WriteLine($"?? Arquivo seria salvo em: C:\\Temp\\Crachas_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        Debug.WriteLine("=== PROCESSO CONCLUÍDO ===");
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        Debug.WriteLine("=== INICIANDO GERAÇÃO DE CAPAS ===");
        
        if (string.IsNullOrEmpty(ArquivoImagem))
        {
            Debug.WriteLine("? ERRO: Nenhum arquivo de imagem selecionado!");
            Debug.WriteLine("AÇÃO NECESSÁRIA: Clique em 'Procurar Arquivo' primeiro");
            return;
        }
        
        Debug.WriteLine($"Arquivo de imagem: {ArquivoImagem}");
        Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simular processamento
        Debug.WriteLine("Verificando arquivo de imagem...");
        await Task.Delay(400);
        
        Debug.WriteLine("Carregando template de capas...");
        await Task.Delay(600);
        
        Debug.WriteLine("Aplicando imagem personalizada...");
        await Task.Delay(900);
        
        Debug.WriteLine("Gerando capas em PDF...");
        await Task.Delay(1100);
        
        // Resultado
        Debug.WriteLine("? SUCESSO: Capas de pastas geradas!");
        Debug.WriteLine($"??? Imagem utilizada: {ArquivoImagem}");
        Debug.WriteLine($"?? Arquivo seria salvo em: C:\\Temp\\Capas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        Debug.WriteLine("=== PROCESSO CONCLUÍDO ===");
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        Debug.WriteLine("=== SELEÇÃO DE ARQUIVO ===");
        Debug.WriteLine("Abrindo seletor de arquivo...");
        
        // Simular seleção de arquivo
        await Task.Delay(800);
        
        // Arquivo exemplo
        ArquivoImagem = @"C:\Exemplo\logo_mcc_cursilho_2024.png";
        
        Debug.WriteLine("? Arquivo selecionado com sucesso!");
        Debug.WriteLine($"?? Caminho: {ArquivoImagem}");
        Debug.WriteLine("?? NOTA: Esta é uma simulação. Na versão final, abrirá um dialog real de seleção de arquivo.");
        Debug.WriteLine("=== SELEÇÃO CONCLUÍDA ===");
    }
}