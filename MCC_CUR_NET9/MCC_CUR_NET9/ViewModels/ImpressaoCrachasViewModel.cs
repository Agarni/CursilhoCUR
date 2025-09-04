using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        var tipo = ImprimeCandidatos ? "Candidatos" : "Responsáveis";
        
        // Simular processamento de impressão
        Console.WriteLine($"??? Iniciando impressão de crachás de {tipo}...");
        await Task.Delay(1500);
        
        // Feedback detalhado
        Console.WriteLine($"? Crachás de {tipo} gerados com sucesso!");
        Console.WriteLine($"?? Cores aplicadas: Nome={CorNome}, Cidade={CorCidade}");
        Console.WriteLine($"?? Arquivo seria salvo em: C:\\Temp\\Crachas_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        if (string.IsNullOrEmpty(ArquivoImagem))
        {
            Console.WriteLine("?? ATENÇÃO: Selecione um arquivo de imagem primeiro!");
            return;
        }
        
        // Simular processamento de capas
        Console.WriteLine("?? Iniciando geração de capas...");
        await Task.Delay(2000);
        
        // Feedback de sucesso
        Console.WriteLine("? Capas de pastas geradas com sucesso!");
        Console.WriteLine($"??? Imagem utilizada: {ArquivoImagem}");
        Console.WriteLine($"?? Arquivo seria salvo em: C:\\Temp\\Capas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        // Simular seleção de arquivo
        Console.WriteLine("?? Abrindo seletor de arquivo...");
        await Task.Delay(800);
        
        // Simular arquivo selecionado
        ArquivoImagem = @"C:\Exemplo\logo_mcc_cursilho.png";
        
        Console.WriteLine("? Arquivo selecionado com sucesso!");
        Console.WriteLine($"?? Caminho: {ArquivoImagem}");
        Console.WriteLine("?? NOTA: Seletor de arquivo será implementado na próxima versão");
    }
}