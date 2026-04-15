using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class FunctionalImpressoesViewModel : ObservableObject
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

    public FunctionalImpressoesViewModel()
    {
        // Inicializar servi�o de PDF
        _pdfService = new PdfReportService();
    }

    partial void OnQuadranteNormalChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteNormal));
        UpdateProperties();
        Debug.WriteLine($"? Selecionado: Quadrante Normal");
    }

    partial void OnQuadrantePaisagemChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadrantePaisagem));
        UpdateProperties();
        Debug.WriteLine($"? Selecionado: Quadrante Paisagem");
    }

    partial void OnQuadranteGruposChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteGrupos));
        UpdateProperties();
        Debug.WriteLine($"? Selecionado: Relat�rio por Grupos");
    }

    partial void OnQuadranteCapasChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(QuadranteCapas));
        UpdateProperties();
        Debug.WriteLine($"? Selecionado: Capas de Pastas");
    }

    partial void OnCursilhistasNormalChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasNormal));
        UpdateProperties();
        Debug.WriteLine($"? Selecionado: Lista de Cursilhistas Normal");
    }

    partial void OnCursilhistasCrachaChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasCracha));
        UpdateProperties();
        Debug.WriteLine($"? Selecionado: Lista de Cursilhistas com Crach�s");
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
            return "Gera um relat�rio em formato retrato com lista completa de candidatos e respons�veis, incluindo nome, cidade, telefone, email e grupo. Ideal para impress�o em papel A4.";
        if (QuadrantePaisagem)
            return "Gera um relat�rio em formato paisagem com lista completa de candidatos e respons�veis, ideal para visualiza��o horizontal em tela ou impress�o em formato landscape.";
        if (QuadranteGrupos)
            return "Gera um relat�rio organizado por grupos, mostrando para cada grupo seus respons�veis, auxiliares e candidatos com todas as informa��es detalhadas.";
        if (QuadranteCapas)
            return "Gera capas personalizadas para pastas dos respons�veis, ideal para organiza��o de documentos do cursilho com design profissional.";
        if (CursilhistasNormal)
            return "Gera lista completa de candidatos agrupados por grupos, com informa��es de nome, cidade, telefone, anivers�rio e email. Formato compacto para consulta.";
        if (CursilhistasCracha)
            return "Gera lista de candidatos com nomes de crach� ao inv�s de telefones, agrupados por grupos. �til durante atividades para identifica��o r�pida.";
        
        return "Selecione uma op��o acima para ver a descri��o detalhada do relat�rio que ser� gerado.";
    }

    [RelayCommand]
    private async Task ImprimirQuadranteAsync()
    {
        try
        {
            var tipo = QuadrantePaisagem ? "Paisagem" : QuadranteGrupos ? "Grupos" : QuadranteCapas ? "Capas" : "Normal";
            
            Debug.WriteLine("=== ?? INICIANDO GERA��O DE RELAT�RIO QUADRANTE ===");
            Debug.WriteLine($"?? Tipo selecionado: {tipo}");
            Debug.WriteLine($"? Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            ShowNotification("Processando", $"Gerando relat�rio {tipo}...");
            
            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                ShowNotification("Aviso", "Nenhum candidato encontrado para o cursilho selecionado.");
                return;
            }
            Debug.WriteLine($"?? Carregados {candidatos.Count} candidatos para o relat�rio");
            
            // Gerar PDF com base no tipo selecionado
            byte[] pdfBytes = tipo switch
            {
                "Paisagem" => _pdfService.GerarQuadrantePaisagem(candidatos),
                "Grupos" => _pdfService.GerarRelatorioGrupos(candidatos),
                "Capas" => _pdfService.GerarCapasPastas(candidatos),
                _ => _pdfService.GerarListaCursilhistas(candidatos)
            };
            
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo tempor�rio
            var fileName = $"Quadrante_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Relat�rio Quadrante {tipo} gerado!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            
            // Abrir arquivo no visualizador padr�o
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padr�o");
            ShowNotification("Conclu�do", $"Relat�rio {tipo} gerado e aberto com sucesso!");
            Debug.WriteLine("=== ? PROCESSO CONCLU�DO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar relat�rio: {ex.Message}");
            Debug.WriteLine($"?? Stack trace: {ex.StackTrace}");
            ShowNotification("Erro", $"Falha ao gerar relat�rio: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        try
        {
            var tipo = CursilhistasCracha ? "com Crach�s" : "Normal";
            
            Debug.WriteLine("=== ?? INICIANDO GERA��O DE LISTA DE CURSILHISTAS ===");
            Debug.WriteLine($"?? Tipo selecionado: {tipo}");
            Debug.WriteLine($"? Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            ShowNotification("Processando", $"Gerando lista de cursilhistas {tipo}...");
            
            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                ShowNotification("Aviso", "Nenhum candidato encontrado para o cursilho selecionado.");
                return;
            }
            Debug.WriteLine($"?? Carregados {candidatos.Count} candidatos para a lista");
            
            // Gerar PDF
            byte[] pdfBytes = _pdfService.GerarListaCursilhistas(candidatos, CursilhistasCracha);
            
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo tempor�rio
            var fileName = $"Cursilhistas_{(CursilhistasCracha ? "Cracha" : "Normal")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Lista de Cursilhistas {tipo} gerada!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            
            // Abrir arquivo no visualizador padr�o
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padr�o");
            ShowNotification("Conclu�do", $"Lista de Cursilhistas {tipo} gerada e aberta com sucesso!");
            Debug.WriteLine("=== ? PROCESSO CONCLU�DO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar lista: {ex.Message}");
            Debug.WriteLine($"?? Stack trace: {ex.StackTrace}");
            ShowNotification("Erro", $"Falha ao gerar lista: {ex.Message}");
        }
    }

    private void ShowNotification(string title, string message)
    {
        Debug.WriteLine($"?? [{title}] {message}");
        // TODO: Implementar notifica��o visual quando necess�rio
        // Por enquanto, o feedback � via Debug Console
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

        Debug.WriteLine($"?? Carregados {candidatos.Count} candidatos do banco para geração de relatório");

        return candidatos;
    }
}