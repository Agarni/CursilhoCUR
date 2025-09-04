using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImpressoesViewModel : ObservableObject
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
        Debug.WriteLine($"Selecionado: Quadrante Normal");
    }

    partial void OnQuadrantePaisagemChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadrantePaisagem));
        UpdateProperties();
        Debug.WriteLine($"Selecionado: Quadrante Paisagem");
    }

    partial void OnQuadranteGruposChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteGrupos));
        UpdateProperties();
        Debug.WriteLine($"Selecionado: Relatório por Grupos");
    }

    partial void OnQuadranteCapasChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteCapas));
        UpdateProperties();
        Debug.WriteLine($"Selecionado: Capas de Pastas");
    }

    partial void OnCursilhistasNormalChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasNormal));
        UpdateProperties();
        Debug.WriteLine($"Selecionado: Lista de Cursilhistas");
    }

    partial void OnCursilhistasCrachaChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasCracha));
        UpdateProperties();
        Debug.WriteLine($"Selecionado: Lista com Crachás");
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
            return "Gera um relatório em formato retrato com lista completa de candidatos e responsáveis, incluindo nome, cidade, telefone, email e grupo. Ideal para impressão em papel A4.";
        if (QuadrantePaisagem)
            return "Gera um relatório em formato paisagem com lista completa de candidatos e responsáveis, ideal para visualização horizontal em tela ou impressão em formato landscape.";
        if (QuadranteGrupos)
            return "Gera um relatório organizado por grupos, mostrando para cada grupo seus responsáveis, auxiliares e candidatos com todas as informações detalhadas.";
        if (QuadranteCapas)
            return "Gera capas personalizadas para pastas dos responsáveis, ideal para organização de documentos do cursilho com design profissional.";
        if (CursilhistasNormal)
            return "Gera lista completa de candidatos agrupados por grupos, com informações de nome, cidade, telefone, aniversário e email. Formato compacto para consulta.";
        if (CursilhistasCracha)
            return "Gera lista de candidatos com nomes de crachá ao invés de telefones, agrupados por grupos. Útil durante atividades para identificação rápida.";
        
        return "Selecione uma das opções acima para ver a descrição detalhada do relatório que será gerado.";
    }

    [RelayCommand]
    private async Task ImprimirQuadranteAsync()
    {
        var tipo = QuadrantePaisagem ? "Paisagem" : QuadranteGrupos ? "Grupos" : QuadranteCapas ? "Capas" : "Normal";
        
        // Debug detalhado
        Debug.WriteLine("=== INICIANDO GERAÇÃO DE RELATÓRIO ===");
        Debug.WriteLine($"Tipo selecionado: Quadrante {tipo}");
        Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simular processamento
        Debug.WriteLine("Processando dados...");
        await Task.Delay(800);
        
        Debug.WriteLine("Gerando PDF...");
        await Task.Delay(1200);
        
        // Resultado
        Debug.WriteLine($"? SUCESSO: Relatório Quadrante {tipo} gerado!");
        Debug.WriteLine($"?? Arquivo seria salvo em: C:\\Temp\\Quadrante_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        Debug.WriteLine("=== PROCESSO CONCLUÍDO ===");
        
        // Simular abertura do arquivo
        Debug.WriteLine("Abrindo arquivo PDF no visualizador padrão...");
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        var tipo = CursilhistasCracha ? "com Crachás" : "Normal";
        
        // Debug detalhado
        Debug.WriteLine("=== INICIANDO GERAÇÃO DE LISTA ===");
        Debug.WriteLine($"Tipo selecionado: Lista {tipo}");
        Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simular processamento
        Debug.WriteLine("Carregando dados de candidatos...");
        await Task.Delay(600);
        
        Debug.WriteLine("Organizando por grupos...");
        await Task.Delay(800);
        
        Debug.WriteLine("Gerando layout PDF...");
        await Task.Delay(1000);
        
        // Resultado
        Debug.WriteLine($"? SUCESSO: Lista de Cursilhistas {tipo} gerada!");
        Debug.WriteLine($"?? Arquivo seria salvo em: C:\\Temp\\Cursilhistas_{(CursilhistasCracha ? "Cracha" : "Normal")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        Debug.WriteLine("=== PROCESSO CONCLUÍDO ===");
        
        // Simular abertura do arquivo
        Debug.WriteLine("Abrindo arquivo PDF no visualizador padrão...");
    }
}