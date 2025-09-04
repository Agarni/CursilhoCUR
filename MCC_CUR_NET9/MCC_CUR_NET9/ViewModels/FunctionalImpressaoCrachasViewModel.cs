using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.Models;
using System.Diagnostics;
using System.IO;

namespace MCC_CUR_NET9.ViewModels;

public partial class FunctionalImpressaoCrachasViewModel : ObservableObject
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

    public FunctionalImpressaoCrachasViewModel()
    {
        _pdfService = new PdfReportService();
    }

    partial void OnImprimeCandidatosChanged(bool value)
    {
        if (value)
        {
            ImprimeResponsaveis = false;
            Debug.WriteLine("? Modo selecionado: Crachás de Candidatos");
        }
    }

    partial void OnImprimeResponsaveisChanged(bool value)
    {
        if (value)
        {
            ImprimeCandidatos = false;
            Debug.WriteLine("? Modo selecionado: Crachás de Responsáveis");
        }
    }

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        try
        {
            var tipo = ImprimeCandidatos ? "Candidatos" : "Responsáveis";
            
            Debug.WriteLine("=== ?? INICIANDO IMPRESSÃO DE CRACHÁS ===");
            Debug.WriteLine($"??? Tipo: {tipo}");
            Debug.WriteLine($"?? Cor Nome: {CorNome}");
            Debug.WriteLine($"??? Cor Cidade: {CorCidade}");
            Debug.WriteLine($"? Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            ShowNotification("Processando", $"Gerando crachás de {tipo}...");
            
            // Obter dados de exemplo para demonstração
            var candidatos = GetCandidatosExemplo();
            Debug.WriteLine($"?? Gerando crachás para {candidatos.Count} {tipo.ToLower()}");
            
            // Gerar PDF de crachás com cores personalizadas
            byte[] pdfBytes = _pdfService.GerarCrachas(candidatos, CorNome, CorCidade, ImprimeCandidatos);
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo temporário
            var fileName = $"Crachas_{tipo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine($"? SUCESSO: Crachás de {tipo} gerados!");
            Debug.WriteLine($"?? Cores aplicadas - Nome: {CorNome}, Cidade: {CorCidade}");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            
            // Abrir arquivo no visualizador padrão
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padrão");
            ShowNotification("Concluído", $"Crachás de {tipo} gerados e abertos com sucesso!");
            Debug.WriteLine("=== ? PROCESSO CONCLUÍDO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar crachás: {ex.Message}");
            Debug.WriteLine($"?? Stack trace: {ex.StackTrace}");
            ShowNotification("Erro", $"Falha ao gerar crachás: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        try
        {
            Debug.WriteLine("=== ?? INICIANDO GERAÇÃO DE CAPAS ===");
            
            if (string.IsNullOrEmpty(ArquivoImagem))
            {
                Debug.WriteLine("?? Nenhuma imagem selecionada, usando layout padrão");
                ShowNotification("Informação", "Usando layout padrão (sem imagem personalizada)");
            }
            else
            {
                Debug.WriteLine($"??? Usando imagem: {ArquivoImagem}");
                
                // Verificar se arquivo existe (para arquivos simulados, não verificar)
                if (!ArquivoImagem.Contains("Exemplo") && !File.Exists(ArquivoImagem))
                {
                    Debug.WriteLine("? Arquivo de imagem não encontrado");
                    ShowNotification("Erro", "Arquivo de imagem não encontrado!");
                    return;
                }
            }
            
            Debug.WriteLine($"? Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            ShowNotification("Processando", "Gerando capas de pastas...");
            
            // Obter dados de exemplo
            var candidatos = GetCandidatosExemplo();
            Debug.WriteLine($"?? Gerando capas para grupos dos {candidatos.Count} candidatos");
            
            // Gerar PDF de capas (com ou sem imagem)
            string? imagemPath = !string.IsNullOrEmpty(ArquivoImagem) && File.Exists(ArquivoImagem) ? ArquivoImagem : null;
            byte[] pdfBytes = _pdfService.GerarCapasPastas(candidatos, imagemPath);
            Debug.WriteLine($"?? PDF gerado: {pdfBytes.Length / 1024:F1} KB");
            
            // Salvar arquivo temporário
            var fileName = $"Capas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var tempPath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(tempPath, pdfBytes);
            
            Debug.WriteLine("? SUCESSO: Capas de pastas geradas!");
            Debug.WriteLine($"?? Arquivo salvo em: {tempPath}");
            
            // Abrir arquivo no visualizador padrão
            ProcessStartInfo psi = new()
            {
                FileName = tempPath,
                UseShellExecute = true
            };
            Process.Start(psi);
            
            Debug.WriteLine("?? Arquivo PDF aberto no visualizador padrão");
            ShowNotification("Concluído", "Capas de pastas geradas e abertas com sucesso!");
            Debug.WriteLine("=== ? PROCESSO CONCLUÍDO ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO ao gerar capas: {ex.Message}");
            Debug.WriteLine($"?? Stack trace: {ex.StackTrace}");
            ShowNotification("Erro", $"Falha ao gerar capas: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task LocalizarArquivoAsync()
    {
        try
        {
            Debug.WriteLine("=== ?? SELEÇÃO DE ARQUIVO ===");
            ShowNotification("Processando", "Selecionando arquivo...");
            
            // Por enquanto, simular seleção de arquivo
            // TODO: Implementar OpenFileDialog quando AvaloniaUI tiver suporte melhor
            await Task.Delay(800);
            
            // Simular arquivo selecionado
            ArquivoImagem = @"C:\Exemplo\logo_mcc_cursilho_2024.png";
            
            Debug.WriteLine("? Arquivo selecionado com sucesso (simulado)!");
            Debug.WriteLine($"?? Caminho: {ArquivoImagem}");
            Debug.WriteLine("?? NOTA: Seletor de arquivo real será implementado na próxima versão");
            
            ShowNotification("Arquivo Selecionado", "Arquivo de exemplo configurado! Funcionalidade de seleção real em desenvolvimento.");
            Debug.WriteLine("=== ? SELEÇÃO CONCLUÍDA ===");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? ERRO na seleção de arquivo: {ex.Message}");
            ShowNotification("Erro", $"Falha na seleção: {ex.Message}");
        }
    }

    private void ShowNotification(string title, string message)
    {
        Debug.WriteLine($"?? [{title}] {message}");
        // TODO: Implementar notificação visual quando necessário
        // Por enquanto, o feedback é via Debug Console
    }
    
    // Método para gerar dados de exemplo (mesmo conjunto do outro ViewModel para consistência)
    private List<Candidato> GetCandidatosExemplo()
    {
        var cidade1 = new Cidade { CidadeId = 1, NomeCidade = "Jaboticabal" };
        var cidade2 = new Cidade { CidadeId = 2, NomeCidade = "Monte Alto" };
        var cidade3 = new Cidade { CidadeId = 3, NomeCidade = "Guariba" };
        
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
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 2, Nome = "Pedro Santos Oliveira", NomeCracha = "Pedro", 
                CandidatoCidade = cidade2, Grupo = grupo1, Cursilho = cursilho,
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 3, Nome = "Paulo Oliveira Costa", NomeCracha = "Paulo", 
                CandidatoCidade = cidade1, Grupo = grupo2, Cursilho = cursilho,
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 4, Nome = "Lucas Costa Silva", NomeCracha = "Lucas", 
                CandidatoCidade = cidade2, Grupo = grupo2, Cursilho = cursilho,
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 5, Nome = "Marcos Ferreira Lima", NomeCracha = "Marcos", 
                CandidatoCidade = cidade3, Grupo = grupo3, Cursilho = cursilho,
                SexoPessoa = Sexo.Masculino 
            },
            new() { 
                Id = 6, Nome = "André Rodrigues Alves", NomeCracha = "André", 
                CandidatoCidade = cidade1, Grupo = grupo3, Cursilho = cursilho,
                SexoPessoa = Sexo.Masculino 
            }
        };
    }
}