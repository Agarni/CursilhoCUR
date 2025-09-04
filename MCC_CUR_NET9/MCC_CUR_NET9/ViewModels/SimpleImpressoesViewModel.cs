using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels;

public partial class SimpleImpressoesViewModel : ObservableObject
{
    [ObservableProperty]
    private bool quadranteNormal = true;

    [ObservableProperty]
    private bool quadrantePaisagem = false;

    [ObservableProperty]
    private bool quadranteGrupos = false;

    [ObservableProperty]
    private bool cursilhistasNormal = false;

    [ObservableProperty]
    private bool cursilhistasCracha = false;

    public string CurrentDescription => GetCurrentDescription();
    public bool IsAnyCursilhistasSelected => CursilhistasNormal || CursilhistasCracha;

    private string GetCurrentDescription()
    {
        if (QuadranteNormal)
            return "Relatório em formato retrato com lista completa de candidatos e responsáveis.";
        if (QuadrantePaisagem)
            return "Relatório em formato paisagem - ideal para visualização horizontal.";
        if (QuadranteGrupos)
            return "Relatório organizado por grupos com informações detalhadas.";
        if (CursilhistasNormal)
            return "Lista de candidatos agrupados por grupos - ideal para consulta rápida.";
        if (CursilhistasCracha)
            return "Lista de candidatos com nomes de crachá - útil durante atividades.";
        
        return "Selecione uma opção para ver a descrição.";
    }

    [RelayCommand]
    private async Task ImprimirQuadranteAsync()
    {
        // TODO: Implementar chamada para service
        await Task.Delay(100); // Simular processamento
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        // TODO: Implementar chamada para service  
        await Task.Delay(100); // Simular processamento
    }
}