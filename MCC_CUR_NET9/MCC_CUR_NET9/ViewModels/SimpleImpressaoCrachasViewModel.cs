using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels;

public partial class SimpleImpressaoCrachasViewModel : ObservableObject
{
    [ObservableProperty]
    private bool imprimeCandidatos = true;

    [ObservableProperty]
    private bool imprimeResponsaveis = false;

    [ObservableProperty]
    private string arquivoImagem = string.Empty;

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        // TODO: Implementar impressão de crachás
        await Task.Delay(100);
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        // TODO: Implementar impressão de capas
        await Task.Delay(100);
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        // TODO: Implementar dialog de arquivo
        await Task.Delay(100);
    }
}