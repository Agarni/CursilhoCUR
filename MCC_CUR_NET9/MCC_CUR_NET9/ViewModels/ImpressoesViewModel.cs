using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImpressoesViewModel : ObservableObject
{
    private readonly IPdfReportService _pdfService;
    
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

    public ImpressoesViewModel()
    {
        // Para teste sem DI, criando instâncias diretamente
        _pdfService = new PdfReportService();
    }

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
        try
        {
            var tipo = QuadrantePaisagem ? "Paisagem" : QuadranteGrupos ? "Grupos" : QuadranteCapas ? "Capas" : "Normal";
            
            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                Debug.WriteLine("Aviso: não há candidatos cadastrados para o cursilho selecionado.");
                return;
            }
            
            Debug.WriteLine($"Carregados {candidatos.Count} candidatos para o relatório");
            
            byte[] pdfBytes = tipo switch
            {
                "Paisagem" => _pdfService.GerarQuadrantePaisagem(candidatos),
                "Grupos" => _pdfService.GerarRelatorioGrupos(candidatos),
                "Capas" => _pdfService.GerarCapasPastas(candidatos),
                _ => _pdfService.GerarListaCursilhistas(candidatos)
            };
            
            // Salvar arquivo
            var fileName = $"Quadrante_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Relatório Quadrante {tipo} gerado!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            Debug.WriteLine($"?? Tamanho: {pdfBytes.Length / 1024:F1} KB");
            
            // Abrir arquivo
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padrão");
            Debug.WriteLine("=== PROCESSO CONCLUÍDO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar relatório: {ex.Message}");
            Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        try
        {
            var tipo = CursilhistasCracha ? "com Crachás" : "Normal";
            
            Debug.WriteLine("=== INICIANDO GERAÇÃO DE LISTA DE CURSILHISTAS ===");
            Debug.WriteLine($"Tipo selecionado: {tipo}");
            Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                Debug.WriteLine("Aviso: não há candidatos cadastrados para o cursilho selecionado.");
                return;
            }
            
            Debug.WriteLine($"Carregados {candidatos.Count} candidatos para a lista");
            
            byte[] pdfBytes = _pdfService.GerarListaCursilhistas(candidatos, CursilhistasCracha);
            
            // Salvar arquivo
            var fileName = $"Cursilhistas_{(CursilhistasCracha ? "Cracha" : "Normal")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Lista de Cursilhistas {tipo} gerada!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            Debug.WriteLine($"?? Tamanho: {pdfBytes.Length / 1024:F1} KB");
            
            // Abrir arquivo
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padrão");
            Debug.WriteLine("=== PROCESSO CONCLUÍDO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar lista: {ex.Message}");
            Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
    
    private async Task<List<Candidato>> LoadCandidatosDoBancoAsync()
    {
        using var context = new CursilhoDbContext();

        var cursilhoPadraoId = MainWindowViewModel.Config.CursilhoPadrao?.CursilhoId;

        IQueryable<Candidato> query = context.Candidatos
            .AsNoTrackingWithIdentityResolution()
            .Include(c => c.Cursilho)
                .ThenInclude(cursilho => cursilho.Cidade)
            .Include(c => c.Grupo)
                .ThenInclude(grupo => grupo.Responsaveis)
            .Include(c => c.CandidatoCidade);

        if (cursilhoPadraoId.HasValue)
        {
            query = query.Where(c => c.CursilhoId == cursilhoPadraoId.Value);
        }

        var candidatos = await query
            .OrderBy(c => c.Grupo.Nome)
            .ThenBy(c => c.Nome)
            .ToListAsync();

        Debug.WriteLine($"Carregados {candidatos.Count} candidatos do banco para geração de relatório.");

        return candidatos;
    }
}