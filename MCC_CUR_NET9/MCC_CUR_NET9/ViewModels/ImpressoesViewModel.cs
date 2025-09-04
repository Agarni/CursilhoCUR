using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.Models;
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

    // Para teste, usando cursilho ID fixo
    private const int CURSILHO_ID_TESTE = 1;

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
            
            Debug.WriteLine("=== INICIANDO GERAÇÃO DE RELATÓRIO QUADRANTE ===");
            Debug.WriteLine($"Tipo selecionado: {tipo}");
            Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            // Dados de exemplo para teste (substitua pela busca real no banco)
            var candidatosExemplo = GetCandidatosExemplo();
            
            Debug.WriteLine($"Carregados {candidatosExemplo.Count} candidatos para o relatório");
            
            byte[] pdfBytes = tipo switch
            {
                "Paisagem" => _pdfService.GerarQuadrantePaisagem(candidatosExemplo),
                "Grupos" => _pdfService.GerarRelatorioGrupos(candidatosExemplo),
                "Capas" => _pdfService.GerarCapasPastas(candidatosExemplo),
                _ => _pdfService.GerarListaCursilhistas(candidatosExemplo)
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
            
            // Dados de exemplo para teste
            var candidatosExemplo = GetCandidatosExemplo();
            
            Debug.WriteLine($"Carregados {candidatosExemplo.Count} candidatos para a lista");
            
            byte[] pdfBytes = _pdfService.GerarListaCursilhistas(candidatosExemplo, CursilhistasCracha);
            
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
    
    // Método para gerar dados de exemplo (remova quando integrar com o banco real)
    private List<Candidato> GetCandidatosExemplo()
    {
        var cidade1 = new Cidade { CidadeId = 1, NomeCidade = "Jaboticabal" };
        var cidade2 = new Cidade { CidadeId = 2, NomeCidade = "Monte Alto" };
        
        var grupo1 = new Grupo { GrupoId = 1, Nome = "Grupo São Pedro" };
        var grupo2 = new Grupo { GrupoId = 2, Nome = "Grupo São Paulo" };
        
        var cursilho = new Cursilho 
        { 
            CursilhoId = 1, 
            DescricaoCursilho = "101º Cursilho Masculino",
            DataInicioCUR = DateTime.Now.AddDays(30),
            DataFimCUR = DateTime.Now.AddDays(32),
            TemaCursilho = "Cristo vive em nós",
            Cidade = cidade1
        };
        
        return new List<Candidato>
        {
            new() { Id = 1, Nome = "João Silva", NomeCracha = "João", CandidatoCidade = cidade1, Grupo = grupo1, Cursilho = cursilho, Telefones = "(16) 99999-1111", Email = "joao@email.com", DataNascimento = DateTime.Now.AddYears(-30), Profissao = "Engenheiro", Paroquia = "São João", SexoPessoa = Sexo.Masculino },
            new() { Id = 2, Nome = "Pedro Santos", NomeCracha = "Pedro", CandidatoCidade = cidade2, Grupo = grupo1, Cursilho = cursilho, Telefones = "(16) 99999-2222", Email = "pedro@email.com", DataNascimento = DateTime.Now.AddYears(-35), Profissao = "Professor", Paroquia = "São Pedro", SexoPessoa = Sexo.Masculino },
            new() { Id = 3, Nome = "Paulo Oliveira", NomeCracha = "Paulo", CandidatoCidade = cidade1, Grupo = grupo2, Cursilho = cursilho, Telefones = "(16) 99999-3333", Email = "paulo@email.com", DataNascimento = DateTime.Now.AddYears(-28), Profissao = "Médico", Paroquia = "São Paulo", SexoPessoa = Sexo.Masculino },
            new() { Id = 4, Nome = "Lucas Costa", NomeCracha = "Lucas", CandidatoCidade = cidade2, Grupo = grupo2, Cursilho = cursilho, Telefones = "(16) 99999-4444", Email = "lucas@email.com", DataNascimento = DateTime.Now.AddYears(-32), Profissao = "Advogado", Paroquia = "São Lucas", SexoPessoa = Sexo.Masculino }
        };
    }
}