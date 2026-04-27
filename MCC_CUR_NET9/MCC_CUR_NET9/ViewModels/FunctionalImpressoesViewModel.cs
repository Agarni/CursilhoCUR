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

    [ObservableProperty]
    private bool cursilhistasListaSimples = false;

    [ObservableProperty]
    private bool cursilhistasQuartos = false;

    [ObservableProperty]
    private bool cursilhistasQuartosPorPagina = false;

    [ObservableProperty]
    private bool financeiroCidade = false;

    [ObservableProperty]
    private bool ordenarPorCidadeENome = false;

    public string CurrentDescription => GetCurrentDescription();
    public bool IsAnyCursilhistasSelected => CursilhistasNormal || CursilhistasCracha || CursilhistasListaSimples || CursilhistasQuartos || CursilhistasQuartosPorPagina || FinanceiroCidade;
    public bool IsOrdenacaoPorCidadeDisponivel => CursilhistasListaSimples;

    public FunctionalImpressoesViewModel()
    {
        // Inicializar serviço de PDF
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
        Debug.WriteLine($"? Selecionado: Relatório por Grupos");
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
        Debug.WriteLine($"? Selecionado: Lista de Cursilhistas com Crachás");
    }

    partial void OnCursilhistasListaSimplesChanged(bool value)
    {
        if (value)
        {
            ClearOtherSelections(nameof(CursilhistasListaSimples));
        }
        else
        {
            OrdenarPorCidadeENome = false;
        }

        UpdateProperties();
        Debug.WriteLine("? Selecionado: Lista Simples de Cursilhistas");
    }

    partial void OnCursilhistasQuartosChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasQuartos));
        UpdateProperties();
        Debug.WriteLine("? Selecionado: Relatório de Quartos");
    }

    partial void OnCursilhistasQuartosPorPaginaChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasQuartosPorPagina));
        UpdateProperties();
        Debug.WriteLine("? Selecionado: Relatório de Quartos (1 por página)");
    }

    partial void OnFinanceiroCidadeChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(FinanceiroCidade));
        UpdateProperties();
        Debug.WriteLine("? Selecionado: Relatório Financeiro por Cidade");
    }

    partial void OnOrdenarPorCidadeENomeChanged(bool value)
    {
        if (value && !CursilhistasListaSimples)
        {
            OrdenarPorCidadeENome = false;
            return;
        }

        UpdateProperties();
    }

    private void UpdateProperties()
    {
        OnPropertyChanged(nameof(CurrentDescription));
        OnPropertyChanged(nameof(IsAnyCursilhistasSelected));
        OnPropertyChanged(nameof(IsOrdenacaoPorCidadeDisponivel));
    }

    private void ClearOtherSelections(string except)
    {
        if (except != nameof(QuadranteNormal)) QuadranteNormal = false;
        if (except != nameof(QuadrantePaisagem)) QuadrantePaisagem = false;
        if (except != nameof(QuadranteGrupos)) QuadranteGrupos = false;
        if (except != nameof(QuadranteCapas)) QuadranteCapas = false;
        if (except != nameof(CursilhistasNormal)) CursilhistasNormal = false;
        if (except != nameof(CursilhistasCracha)) CursilhistasCracha = false;
        if (except != nameof(CursilhistasListaSimples)) CursilhistasListaSimples = false;
        if (except != nameof(CursilhistasQuartos)) CursilhistasQuartos = false;
        if (except != nameof(CursilhistasQuartosPorPagina)) CursilhistasQuartosPorPagina = false;
        if (except != nameof(FinanceiroCidade)) FinanceiroCidade = false;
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
        if (CursilhistasListaSimples)
            return OrdenarPorCidadeENome
                ? "Gera uma listagem simples de cursilhistas, sem separação por grupos, com colunas Nome, Cidade e Anotações. Ordenação por cidade e nome."
                : "Gera uma listagem simples de cursilhistas, sem separação por grupos, com colunas Nome, Cidade e Anotações. Ordenação alfabética por nome.";
        if (CursilhistasQuartos)
            return "Gera relatório de quartos dos cursilhistas com nome, cidade, grupo e telefone, agrupando os participantes por número do quarto.";
        if (CursilhistasQuartosPorPagina)
            return "Gera relatório em formato paisagem com um quarto por página, destacando o número do quarto no topo e listando os cursilhistas no formato Nome (Cidade).";
        if (FinanceiroCidade)
            return "Gera relatório financeiro agrupado por cidade com responsáveis e cursilhistas, exibindo totais de quantidade e valores por cidade com base nas taxas do cursilho.";
        
        return "Selecione uma opção acima para ver a descrição detalhada do relatório que será gerado.";
    }

    [RelayCommand]
    private async Task ImprimirQuadranteAsync()
    {
        try
        {
            var tipo = QuadrantePaisagem ? "Paisagem" : QuadranteGrupos ? "Grupos" : QuadranteCapas ? "Capas" : "Normal";
            
            Debug.WriteLine("=== ?? INICIANDO GERAÇÃO DE RELATÓRIO QUADRANTE ===");
            Debug.WriteLine($"?? Tipo selecionado: {tipo}");
            Debug.WriteLine($"? Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            ShowNotification("Processando", $"Gerando relatório {tipo}...");
            
            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                ShowNotification("Aviso", "Nenhum candidato encontrado para o cursilho selecionado.");
                return;
            }
            Debug.WriteLine($"?? Carregados {candidatos.Count} candidatos para o relatório");
            
            // Gerar PDF com base no tipo selecionado
            byte[] pdfBytes = tipo switch
            {
                "Paisagem" => _pdfService.GerarQuadrantePaisagem(candidatos),
                "Grupos" => _pdfService.GerarRelatorioGrupos(candidatos),
                "Capas" => _pdfService.GerarCapasPastas(candidatos),
                _ => _pdfService.GerarListaCursilhistas(candidatos)
            };
            
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo temporário
            var fileName = $"Quadrante_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Relatório Quadrante {tipo} gerado!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            
            // Abrir arquivo no visualizador padrão
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padrão");
            ShowNotification("Concluído", $"Relatório {tipo} gerado e aberto com sucesso!");
            Debug.WriteLine("=== ? PROCESSO CONCLUÍDO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar relatório: {ex.Message}");
            Debug.WriteLine($"?? Stack trace: {ex.StackTrace}");
            ShowNotification("Erro", $"Falha ao gerar relatório: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ImprimirCursilhistasAsync()
    {
        try
        {
            var tipo = CursilhistasCracha ? "com Crachás"
                : CursilhistasListaSimples ? (OrdenarPorCidadeENome ? "Simples (Cidade e Nome)" : "Simples (Alfabética)")
                : CursilhistasQuartos ? "de Quartos"
                : CursilhistasQuartosPorPagina ? "de Quartos por Página"
                : FinanceiroCidade ? "Financeiro"
                : "Normal";
            
            Debug.WriteLine("=== ?? INICIANDO GERAÇÃO DE LISTA DE CURSILHISTAS ===");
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
            byte[] pdfBytes = FinanceiroCidade
                ? _pdfService.GerarRelatorioFinanceiro(candidatos)
                : CursilhistasQuartosPorPagina
                    ? _pdfService.GerarRelatorioQuartosPorPagina(candidatos)
                : CursilhistasQuartos
                    ? _pdfService.GerarRelatorioQuartos(candidatos)
                : CursilhistasListaSimples
                    ? _pdfService.GerarListaCursilhistasSimples(candidatos, OrdenarPorCidadeENome)
                    : _pdfService.GerarListaCursilhistas(candidatos, CursilhistasCracha);
            
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo temporário
            var fileName = FinanceiroCidade
                ? $"Financeiro_Cidade_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                : CursilhistasQuartosPorPagina
                    ? $"Cursilhistas_Quartos_Por_Pagina_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                : CursilhistasQuartos
                    ? $"Cursilhistas_Quartos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                    : CursilhistasListaSimples
                        ? $"Cursilhistas_Lista_Simples_{(OrdenarPorCidadeENome ? "Cidade_Nome" : "Nome")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                    : $"Cursilhistas_{(CursilhistasCracha ? "Cracha" : "Normal")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Lista de Cursilhistas {tipo} gerada!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            
            // Abrir arquivo no visualizador padrão
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padrão");
            ShowNotification("Concluído", $"Lista de Cursilhistas {tipo} gerada e aberta com sucesso!");
            Debug.WriteLine("=== ? PROCESSO CONCLUÍDO ===");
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
        // TODO: Implementar notificação visual quando necessário
        // Por enquanto, o feedback é via Debug Console
    }
    
    private async Task<List<Candidato>> LoadCandidatosDoBancoAsync()
    {
        using var context = new CursilhoDbContext();

        var cursilhoPadraoId = MainWindowViewModel.Config.CursilhoPadrao?.CursilhoId;

        IQueryable<Candidato> query = context.Candidatos
            .AsNoTrackingWithIdentityResolution()
            .Include(c => c.Cursilho)
                .ThenInclude(cursilho => cursilho.Cidade)
            .Include(c => c.Cursilho)
                .ThenInclude(cursilho => cursilho.Responsaveis)
                    .ThenInclude(responsavel => responsavel.Cidade)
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