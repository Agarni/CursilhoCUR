using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CursilhoCUR.Models;
using System.Diagnostics;
using CursilhoCUR.Dados;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;

namespace CursilhoCUR.ViewModels;

public partial class FunctionalImpressoesViewModel : BaseImpressaoViewModel
{
    [ObservableProperty]
    private bool incluirCapaQuadrante;

    [ObservableProperty]
    private bool quadranteNormal = true;

    [ObservableProperty]
    private bool quadranteCapas;

    [ObservableProperty]
    private bool quadrantePaisagem;

    [ObservableProperty]
    private bool quadranteGrupos;

    [ObservableProperty]
    private bool cursilhistasNormal;

    [ObservableProperty]
    private bool cursilhistasCracha;

    [ObservableProperty]
    private bool cursilhistasListaSimples;

    [ObservableProperty]
    private bool cursilhistasQuartos;

    [ObservableProperty]
    private bool cursilhistasQuartosPorPagina;

    [ObservableProperty]
    private bool financeiroCidade;

    [ObservableProperty]
    private bool ordenarPorCidadeENome;

    public string CurrentDescription => GetCurrentDescription();
    public bool IsAnyCursilhistasSelected => CursilhistasNormal || CursilhistasCracha || CursilhistasListaSimples || CursilhistasQuartos || CursilhistasQuartosPorPagina || FinanceiroCidade;
    public bool PodeIncluirCapaQuadrante => !IsAnyCursilhistasSelected && !QuadranteCapas;
    public bool IsOrdenacaoPorCidadeDisponivel => CursilhistasListaSimples;

    partial void OnQuadranteNormalChanged(bool value) { if (value) ClearOtherSelections(nameof(QuadranteNormal)); UpdateProperties(); }
    partial void OnQuadrantePaisagemChanged(bool value) { if (value) ClearOtherSelections(nameof(QuadrantePaisagem)); UpdateProperties(); }
    partial void OnQuadranteGruposChanged(bool value) { if (value) ClearOtherSelections(nameof(QuadranteGrupos)); UpdateProperties(); }
    partial void OnQuadranteCapasChanged(bool value) { if (value) ClearOtherSelections(nameof(QuadranteCapas)); UpdateProperties(); }
    partial void OnCursilhistasNormalChanged(bool value) { if (value) ClearOtherSelections(nameof(CursilhistasNormal)); UpdateProperties(); }
    partial void OnCursilhistasCrachaChanged(bool value) { if (value) ClearOtherSelections(nameof(CursilhistasCracha)); UpdateProperties(); }
    partial void OnCursilhistasListaSimplesChanged(bool value)
    {
        if (value) ClearOtherSelections(nameof(CursilhistasListaSimples));
        else OrdenarPorCidadeENome = false;
        UpdateProperties();
    }
    partial void OnCursilhistasQuartosChanged(bool value) { if (value) ClearOtherSelections(nameof(CursilhistasQuartos)); UpdateProperties(); }
    partial void OnCursilhistasQuartosPorPaginaChanged(bool value) { if (value) ClearOtherSelections(nameof(CursilhistasQuartosPorPagina)); UpdateProperties(); }
    partial void OnFinanceiroCidadeChanged(bool value) { if (value) ClearOtherSelections(nameof(FinanceiroCidade)); UpdateProperties(); }

    partial void OnOrdenarPorCidadeENomeChanged(bool value)
    {
        if (value && !CursilhistasListaSimples) { OrdenarPorCidadeENome = false; return; }
        UpdateProperties();
    }

    private void UpdateProperties()
    {
        OnPropertyChanged(nameof(CurrentDescription));
        OnPropertyChanged(nameof(IsAnyCursilhistasSelected));
        OnPropertyChanged(nameof(IsOrdenacaoPorCidadeDisponivel));
        OnPropertyChanged(nameof(PodeIncluirCapaQuadrante));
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
            return "Gera uma capa para cada grupo de cursilhistas. Para capas individuais dos responsáveis, utilize a tela Crachás e capas.";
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

            ShowNotification("Processando", $"Gerando relatório {tipo}...");

            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                ShowNotification("Aviso", "Nenhum candidato encontrado para o cursilho selecionado.");
                return;
            }

            byte[] pdfBytes = tipo switch
            {
                "Paisagem" => PdfService.GerarQuadrantePaisagem(candidatos),
                "Grupos" => PdfService.GerarRelatorioGrupos(candidatos),
                "Capas" => PdfService.GerarCapasPastas(candidatos),
                _ => PdfService.GerarListaCursilhistas(candidatos)
            };

            if (IncluirCapaQuadrante && !QuadranteCapas)
            {
                var cursilho = MainWindowViewModel.Config.CursilhoPadrao ?? throw new InvalidOperationException("Selecione um cursilho para gerar a capa.");
                using var db = new CursilhoDbContext();
                var configuracao = await db.ConfiguracoesImpressao.AsNoTracking().SingleOrDefaultAsync(c => c.CursilhoId == cursilho.CursilhoId);
                var capa = PdfService.GerarCapaQuadrante(cursilho, configuracao ?? new ConfiguracaoImpressao());
                pdfBytes = CombinarPdf(capa, pdfBytes);
            }

            var fileName = $"Quadrante_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            await ExportService.ExportAndOpenAsync(pdfBytes, fileName);

            ShowNotification("Concluído", $"Relatório {tipo} gerado e aberto com sucesso!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"ERRO ao gerar relatório: {ex.Message}");
            ShowNotification("Erro", $"Falha ao gerar relatório: {ex.Message}");
        }
    }

    private static byte[] CombinarPdf(byte[] capa, byte[] quadrante)
    {
        var diretorio = Path.Combine(Path.GetTempPath(), $"cursilhocur-pdf-{Guid.NewGuid():N}");
        Directory.CreateDirectory(diretorio);
        try
        {
            var arquivoCapa = Path.Combine(diretorio, "capa.pdf");
            var arquivoQuadrante = Path.Combine(diretorio, "quadrante.pdf");
            var resultado = Path.Combine(diretorio, "resultado.pdf");
            File.WriteAllBytes(arquivoCapa, capa);
            File.WriteAllBytes(arquivoQuadrante, quadrante);
            DocumentOperation.LoadFile(arquivoCapa).MergeFile(arquivoQuadrante).Save(resultado);
            return File.ReadAllBytes(resultado);
        }
        finally { Directory.Delete(diretorio, true); }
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

            ShowNotification("Processando", $"Gerando lista de cursilhistas {tipo}...");

            var candidatos = await LoadCandidatosDoBancoAsync();
            if (candidatos.Count == 0)
            {
                ShowNotification("Aviso", "Nenhum candidato encontrado para o cursilho selecionado.");
                return;
            }

            var responsaveis = (CursilhistasQuartos || CursilhistasQuartosPorPagina)
                ? await LoadResponsaveisDoBancoAsync()
                : new List<Responsavel>();

            byte[] pdfBytes = FinanceiroCidade
                ? PdfService.GerarRelatorioFinanceiro(candidatos)
                : CursilhistasQuartosPorPagina
                    ? PdfService.GerarRelatorioQuartosPorPagina(candidatos, responsaveis)
                : CursilhistasQuartos
                    ? PdfService.GerarRelatorioQuartos(candidatos, responsaveis)
                : CursilhistasListaSimples
                    ? PdfService.GerarListaCursilhistasSimples(candidatos, OrdenarPorCidadeENome)
                    : PdfService.GerarListaCursilhistas(candidatos, CursilhistasCracha);

            var fileName = FinanceiroCidade
                ? $"Financeiro_Cidade_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                : CursilhistasQuartosPorPagina
                    ? $"Cursilhistas_Quartos_Por_Pagina_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                : CursilhistasQuartos
                    ? $"Cursilhistas_Quartos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                : CursilhistasListaSimples
                    ? $"Cursilhistas_Lista_Simples_{(OrdenarPorCidadeENome ? "Cidade_Nome" : "Nome")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                    : $"Cursilhistas_{(CursilhistasCracha ? "Cracha" : "Normal")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            await ExportService.ExportAndOpenAsync(pdfBytes, fileName);

            ShowNotification("Concluído", $"Lista de Cursilhistas {tipo} gerada e aberta com sucesso!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"ERRO ao gerar lista: {ex.Message}");
            ShowNotification("Erro", $"Falha ao gerar lista: {ex.Message}");
        }
    }
}
