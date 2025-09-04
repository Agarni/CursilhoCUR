using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.Models;
using System.Diagnostics;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImpressaoCrachasViewModel : ObservableObject
{
    private readonly IPdfReportService _pdfService;
    
    [ObservableProperty]
    private bool imprimeCandidatos = true;

    [ObservableProperty]
    private bool imprimeResponsaveis = false;

    [ObservableProperty]
    private string corNome = "#2196F3";

    [ObservableProperty]
    private string corCidade = "#4CAF50";

    [ObservableProperty]
    private string arquivoImagem = string.Empty;

    public ImpressaoCrachasViewModel()
    {
        _pdfService = new PdfReportService();
    }

    partial void OnImprimeCandidatosChanged(bool value)
    {
        if (value)
        {
            ImprimeResponsaveis = false;
            Debug.WriteLine("Modo selecionado: Crachás de Candidatos");
        }
    }

    partial void OnImprimeResponsaveisChanged(bool value)
    {
        if (value)
        {
            ImprimeCandidatos = false;
            Debug.WriteLine("Modo selecionado: Crachás de Responsáveis");
        }
    }

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        try
        {
            var tipo = ImprimeCandidatos ? "Candidatos" : "Responsáveis";
            
            Debug.WriteLine("=== INICIANDO IMPRESSÃO DE CRACHÁS ===");
            Debug.WriteLine($"Tipo: {tipo}");
            Debug.WriteLine($"Cor Nome: {CorNome}");
            Debug.WriteLine($"Cor Cidade: {CorCidade}");
            Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            // Dados de exemplo (substitua pela busca real no banco)
            var candidatos = GetCandidatosExemplo();
            
            Debug.WriteLine($"Gerando crachás para {candidatos.Count} {tipo.ToLower()}");
            
            byte[] pdfBytes = _pdfService.GerarCrachas(candidatos, CorNome, CorCidade, ImprimeCandidatos);
            
            // Salvar arquivo
            var fileName = $"Crachas_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Crachás de {tipo} gerados!");
            Debug.WriteLine($"?? Cores aplicadas - Nome: {CorNome}, Cidade: {CorCidade}");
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
            Debug.WriteLine($"? ERRO ao gerar crachás: {ex.Message}");
            Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        try
        {
            Debug.WriteLine("=== INICIANDO GERAÇÃO DE CAPAS ===");
            
            if (string.IsNullOrEmpty(ArquivoImagem))
            {
                Debug.WriteLine("?? Nenhuma imagem selecionada, usando layout padrão");
            }
            else
            {
                Debug.WriteLine($"??? Usando imagem: {ArquivoImagem}");
            }
            
            Debug.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            // Dados de exemplo
            var candidatos = GetCandidatosExemplo();
            
            Debug.WriteLine($"Gerando capas para grupos dos {candidatos.Count} candidatos");
            
            byte[] pdfBytes = _pdfService.GerarCapasPastas(candidatos, 
                !string.IsNullOrEmpty(ArquivoImagem) && File.Exists(ArquivoImagem) ? ArquivoImagem : null);
            
            // Salvar arquivo
            var fileName = $"Capas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine("? SUCESSO: Capas de pastas geradas!");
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
            Debug.WriteLine($"? ERRO ao gerar capas: {ex.Message}");
            Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        try
        {
            Debug.WriteLine("=== SELEÇÃO DE ARQUIVO ===");
            
            // Por enquanto, simular seleção de arquivo
            // TODO: Implementar dialog de seleção quando AvaloniaUI tiver suporte melhor
            await Task.Delay(500);
            
            ArquivoImagem = @"C:\Exemplo\logo_mcc_cursilho_2024.png";
            
            Debug.WriteLine("? Arquivo selecionado (simulado)!");
            Debug.WriteLine($"?? Caminho: {ArquivoImagem}");
            Debug.WriteLine("?? NOTA: Funcionalidade de seleção real será implementada na próxima versão");
            Debug.WriteLine("=== SELEÇÃO CONCLUÍDA ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO na seleção de arquivo: {ex.Message}");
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
            new() { Id = 1, Nome = "João Silva", NomeCracha = "João", CandidatoCidade = cidade1, Grupo = grupo1, Cursilho = cursilho },
            new() { Id = 2, Nome = "Pedro Santos", NomeCracha = "Pedro", CandidatoCidade = cidade2, Grupo = grupo1, Cursilho = cursilho },
            new() { Id = 3, Nome = "Paulo Oliveira", NomeCracha = "Paulo", CandidatoCidade = cidade1, Grupo = grupo2, Cursilho = cursilho },
            new() { Id = 4, Nome = "Lucas Costa", NomeCracha = "Lucas", CandidatoCidade = cidade2, Grupo = grupo2, Cursilho = cursilho }
        };
    }
}