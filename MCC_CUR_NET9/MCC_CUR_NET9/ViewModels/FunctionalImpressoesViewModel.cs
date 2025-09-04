using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.Models;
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
            
            // Obter dados de exemplo para demonstração
            var candidatos = GetCandidatosExemplo();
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
            var tipo = CursilhistasCracha ? "com Crachás" : "Normal";
            
            Debug.WriteLine("=== ?? INICIANDO GERAÇÃO DE LISTA DE CURSILHISTAS ===");
            Debug.WriteLine($"?? Tipo selecionado: {tipo}");
            Debug.WriteLine($"? Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            ShowNotification("Processando", $"Gerando lista de cursilhistas {tipo}...");
            
            // Obter dados de exemplo
            var candidatos = GetCandidatosExemplo();
            Debug.WriteLine($"?? Carregados {candidatos.Count} candidatos para a lista");
            
            // Gerar PDF
            byte[] pdfBytes = _pdfService.GerarListaCursilhistas(candidatos, CursilhistasCracha);
            
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo temporário
            var fileName = $"Cursilhistas_{(CursilhistasCracha ? "Cracha" : "Normal")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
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
    
    // Método para gerar dados de exemplo (substitua pela integração com banco de dados real)
    private List<Candidato> GetCandidatosExemplo()
    {
        var cidade1 = new Cidade { CidadeId = 1, NomeCidade = "Jaboticabal" };
        var cidade2 = new Cidade { CidadeId = 2, NomeCidade = "Monte Alto" };
        var cidade3 = new Cidade { CidadeId = 3, NomeCidade = "Guariba" };
        var cidade4 = new Cidade { CidadeId = 4, NomeCidade = "Pitangueiras" };
        
        var grupo1 = new Grupo { GrupoId = 1, Nome = "Grupo São Pedro" };
        var grupo2 = new Grupo { GrupoId = 2, Nome = "Grupo São Paulo" };
        var grupo3 = new Grupo { GrupoId = 3, Nome = "Grupo São João" };
        
        var cursilho = new Cursilho 
        { 
            CursilhoId = 1, 
            DescricaoCursilho = "101º Cursilho Masculino",
            DataInicioCUR = DateTime.Now.AddDays(30),
            DataFimCUR = DateTime.Now.AddDays(32),
            TemaCursilho = "Cristo vive em nós e caminha conosco",
            Cidade = cidade1
        };
        
        return new List<Candidato>
        {
            new() { 
                Id = 1, Nome = "João Silva Santos", NomeCracha = "João", 
                CandidatoCidade = cidade1, Grupo = grupo1, Cursilho = cursilho, 
                Telefones = "(16) 99999-1111", Email = "joao.silva@email.com", 
                DataNascimento = DateTime.Now.AddYears(-30), Profissao = "Engenheiro Civil", 
                Paroquia = "Paróquia São João Batista", NomePadrinho = "Carlos Silva",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 2, Nome = "Pedro Santos Oliveira", NomeCracha = "Pedro", 
                CandidatoCidade = cidade2, Grupo = grupo1, Cursilho = cursilho, 
                Telefones = "(16) 99999-2222", Email = "pedro.santos@email.com", 
                DataNascimento = DateTime.Now.AddYears(-35), Profissao = "Professor de História", 
                Paroquia = "Paróquia São Pedro Apóstolo", NomePadrinho = "Antônio Santos",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 3, Nome = "Paulo Oliveira Costa", NomeCracha = "Paulo", 
                CandidatoCidade = cidade1, Grupo = grupo2, Cursilho = cursilho, 
                Telefones = "(16) 99999-3333", Email = "paulo.oliveira@email.com", 
                DataNascimento = DateTime.Now.AddYears(-28), Profissao = "Médico Cardiologista", 
                Paroquia = "Paróquia São Paulo Apóstolo", NomePadrinho = "José Oliveira",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 4, Nome = "Lucas Costa Silva", NomeCracha = "Lucas", 
                CandidatoCidade = cidade2, Grupo = grupo2, Cursilho = cursilho, 
                Telefones = "(16) 99999-4444", Email = "lucas.costa@email.com", 
                DataNascimento = DateTime.Now.AddYears(-32), Profissao = "Advogado Criminalista", 
                Paroquia = "Paróquia São Lucas Evangelista", NomePadrinho = "Roberto Costa",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 5, Nome = "Marcos Ferreira Lima", NomeCracha = "Marcos", 
                CandidatoCidade = cidade3, Grupo = grupo3, Cursilho = cursilho, 
                Telefones = "(16) 99999-5555", Email = "marcos.ferreira@email.com", 
                DataNascimento = DateTime.Now.AddYears(-29), Profissao = "Empresário", 
                Paroquia = "Paróquia São Marcos", NomePadrinho = "Fernando Lima",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 6, Nome = "André Rodrigues Alves", NomeCracha = "André", 
                CandidatoCidade = cidade4, Grupo = grupo3, Cursilho = cursilho, 
                Telefones = "(16) 99999-6666", Email = "andre.rodrigues@email.com", 
                DataNascimento = DateTime.Now.AddYears(-33), Profissao = "Contador", 
                Paroquia = "Paróquia Santo André", NomePadrinho = "Ricardo Alves",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 7, Nome = "Felipe Nascimento Pereira", NomeCracha = "Felipe", 
                CandidatoCidade = cidade1, Grupo = grupo1, Cursilho = cursilho, 
                Telefones = "(16) 99999-7777", Email = "felipe.nascimento@email.com", 
                DataNascimento = DateTime.Now.AddYears(-26), Profissao = "Arquiteto", 
                Paroquia = "Paróquia São Felipe", NomePadrinho = "Eduardo Pereira",
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 8, Nome = "Rafael Martins Souza", NomeCracha = "Rafael", 
                CandidatoCidade = cidade3, Grupo = grupo2, Cursilho = cursilho, 
                Telefones = "(16) 99999-8888", Email = "rafael.martins@email.com", 
                DataNascimento = DateTime.Now.AddYears(-31), Profissao = "Farmacêutico", 
                Paroquia = "Paróquia São Rafael", NomePadrinho = "Luís Souza",
                SexoPessoa = Sexo.Masculino 
            }
        };
    }
}