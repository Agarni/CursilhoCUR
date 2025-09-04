using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace MCC_CUR_NET9.ViewModels;

public partial class FunctionalImpressoesViewModel : ObservableObject
{
    [ObservableProperty]
    private bool quadranteNormal = true;

    [ObservableProperty]
    private bool quadranteCapas = false;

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

    partial void OnQuadranteNormalChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteNormal));
        UpdateProperties();
    }

    partial void OnQuadrantePaisagemChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadrantePaisagem));
        UpdateProperties();
    }

    partial void OnQuadranteGruposChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteGrupos));
        UpdateProperties();
    }

    partial void OnQuadranteCapasChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteCapas));
        UpdateProperties();
    }

    partial void OnCursilhistasNormalChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasNormal));
        UpdateProperties();
    }

    partial void OnCursilhistasCrachaChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasCracha));
        UpdateProperties();
    }

    private void UpdateProperties()
    {
        OnPropertyChanged(nameof(CurrentDescription));
        OnPropertyChanged(nameof(IsAnyCursilhistasSelected));
    }

    private void ClearOtherSelections(string except)
    {
        if (except != nameof(QuadranteNormal)) QuadranteNormal = false;
        if (except != nameof(QuadrantePaisagem)) QuadrantePaisagem = false;
        if (except != nameof(QuadranteGrupos)) QuadranteGrupos = false;
        if (except != nameof(QuadranteCapas)) QuadranteCapas = false;
        if (except != nameof(CursilhistasNormal)) CursilhistasNormal = false;
        if (except != nameof(CursilhistasCracha)) CursilhistasCracha = false;
    }

    private string GetCurrentDescription()
    {
        if (QuadranteNormal)
            return "Gera um relatório em formato retrato com lista completa de candidatos e responsáveis, incluindo nome, cidade, telefone, email e grupo.";
        if (QuadrantePaisagem)
            return "Gera um relatório em formato paisagem com lista completa de candidatos e responsáveis, ideal para visualização horizontal.";
        if (QuadranteGrupos)
            return "Gera um relatório organizado por grupos, mostrando responsáveis, auxiliares e candidatos com informações detalhadas.";
        if (QuadranteCapas)
            return "Gera capas personalizadas para pastas dos responsáveis, ideal para organização de documentos.";
        if (CursilhistasNormal)
            return "Gera lista completa de candidatos agrupados por grupos, com nome, cidade, telefone, aniversário e email.";
        if (CursilhistasCracha)
            return "Gera lista de candidatos com nomes de crachá ao invés de telefones, agrupados por grupos.";
        
        return "Selecione uma opção acima para ver a descrição detalhada do relatório.";
    }

    [RelayCommand]
    private async Task ImprimirQuadranteAsync()
    {
        var tipo = QuadrantePaisagem ? "Paisagem" : QuadranteGrupos ? "Grupos" : "Normal";
        
        // Simular geração de PDF
        await Task.Delay(1000);
        
        // Mostrar resultado
        Debug.WriteLine($"? Relatório Quadrante {tipo} gerado com sucesso!");
        
        // TODO: Integrar com QuestPDF quando services estiverem prontos
        ShowNotification("Sucesso", $"Relatório Quadrante {tipo} seria gerado aqui!");
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        var tipo = CursilhistasCracha ? "com Crachás" : "Normal";
        
        // Simular geração de PDF
        await Task.Delay(1000);
        
        // Mostrar resultado  
        Debug.WriteLine($"? Lista de Cursilhistas {tipo} gerada com sucesso!");
        
        ShowNotification("Sucesso", $"Lista de Cursilhistas {tipo} seria gerada aqui!");
    }

    private void ShowNotification(string title, string message)
    {
        Debug.WriteLine($"[{title}] {message}");
        // TODO: Implementar notificação visual quando UI estiver estável
    }
}