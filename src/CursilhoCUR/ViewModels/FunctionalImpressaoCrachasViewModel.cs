using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CursilhoCUR.Dados;
using CursilhoCUR.Messages;
using CursilhoCUR.Models;
using Microsoft.EntityFrameworkCore;

namespace CursilhoCUR.ViewModels;

public partial class FunctionalImpressaoCrachasViewModel : BaseImpressaoViewModel
{
    private IStorageProvider? storageProvider;
    public string[] PosicoesImagem { get; } = ["Superior", "Esquerda", "Direita", "Marca d'água", "Sem imagem"];
    [ObservableProperty] private ConfiguracaoImpressao configuracao = new();
    [ObservableProperty] private bool imprimeCandidatos = true;
    [ObservableProperty] private bool imprimeResponsaveis;
    [ObservableProperty] private Bitmap? previaCracha;
    [ObservableProperty] private Bitmap? previaCapa;

    public FunctionalImpressaoCrachasViewModel()
    {
        WeakReferenceMessenger.Default.Register<CursilhoPadraoChangedMessage>(this, (r, m) => CarregarConfiguracao());
        CarregarConfiguracao();
    }

    public void SetStorageProvider(IStorageProvider provider) => storageProvider = provider;
    partial void OnImprimeCandidatosChanged(bool value) { if (value) ImprimeResponsaveis = false; }
    partial void OnImprimeResponsaveisChanged(bool value) { if (value) ImprimeCandidatos = false; }

    private void CarregarConfiguracao()
    {
        try
        {
            var id = MainWindowViewModel.Config.CursilhoPadrao?.CursilhoId;
            using var db = new CursilhoDbContext();
            Configuracao = id.HasValue ? db.ConfiguracoesImpressao.AsNoTracking().SingleOrDefault(c => c.CursilhoId == id) ?? new ConfiguracaoImpressao { CursilhoId = id.Value } : new ConfiguracaoImpressao();
            AtualizarPrevia(true);
            AtualizarPrevia(false);
            ShowNotification("Informação", id.HasValue ? "Configurações do cursilho carregadas." : "Selecione um cursilho para configurar a impressão.");
        }
        catch (Exception ex) { ShowNotification("Erro", $"Não foi possível carregar as configurações: {ex.Message}"); }
    }

    private void AtualizarPrevia(bool cracha)
    {
        var bytes = cracha ? Configuracao.ImagemCracha : Configuracao.ImagemCapa;
        Bitmap? imagem = null;
        if (bytes is { Length: > 0 })
        {
            using var stream = new MemoryStream(bytes);
            imagem = new Bitmap(stream);
        }
        if (cracha) { var anterior = PreviaCracha; PreviaCracha = imagem; anterior?.Dispose(); }
        else { var anterior = PreviaCapa; PreviaCapa = imagem; anterior?.Dispose(); }
    }

    [RelayCommand] private Task SelecionarImagemCrachaAsync() => SelecionarImagemAsync(true);
    [RelayCommand] private Task SelecionarImagemCapaAsync() => SelecionarImagemAsync(false);
    [RelayCommand] private void RemoverImagemCracha() { Configuracao.ImagemCracha = null; AtualizarPrevia(true); }
    [RelayCommand] private void RemoverImagemCapa() { Configuracao.ImagemCapa = null; AtualizarPrevia(false); }

    private async Task SelecionarImagemAsync(bool cracha)
    {
        try
        {
            if (storageProvider is null) throw new InvalidOperationException("Seletor de arquivos indisponível.");
            if (Configuracao.LimiteImagemMb is < 1 or > 25) throw new InvalidOperationException("O limite de imagem deve estar entre 1 e 25 MB.");
            var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = cracha ? "Selecionar imagem do crachá" : "Selecionar imagem da capa",
                AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType("Imagens PNG e JPEG") { Patterns = ["*.png", "*.jpg", "*.jpeg"] }]
            });
            if (files.Count == 0) return;
            await using var stream = await files[0].OpenReadAsync();
            using var memory = new MemoryStream();
            var buffer = new byte[81920];
            int lidos;
            while ((lidos = await stream.ReadAsync(buffer)) > 0)
            {
                if (memory.Length + lidos > (long)Configuracao.LimiteImagemMb * 1024 * 1024)
                    throw new InvalidOperationException("A imagem excede o limite definido. Escolha uma imagem menor ou aumente o limite.");
                memory.Write(buffer, 0, lidos);
            }
            var bytes = memory.ToArray();
            using (var verify = new MemoryStream(bytes)) using (var bitmap = new Bitmap(verify)) { }
            if (cracha) Configuracao.ImagemCracha = bytes; else Configuracao.ImagemCapa = bytes;
            AtualizarPrevia(cracha);
            ShowNotification("Imagem selecionada", "Salve as configurações para mantê-la no cursilho.");
        }
        catch (Exception ex) { ShowNotification("Erro", $"Não foi possível carregar a imagem: {ex.Message}"); }
    }

    private async Task SalvarAsync()
    {
        var id = MainWindowViewModel.Config.CursilhoPadrao?.CursilhoId;
        if (!id.HasValue || Configuracao.CursilhoId != id) throw new InvalidOperationException("Selecione um cursilho antes de salvar.");
        var erro = Configuracao.Validar();
        if (erro != null) throw new InvalidOperationException(erro);
        using var db = new CursilhoDbContext();
        var existente = await db.ConfiguracoesImpressao.FindAsync(id.Value);
        if (existente is null) db.ConfiguracoesImpressao.Add(Configuracao);
        else db.Entry(existente).CurrentValues.SetValues(Configuracao);
        await db.SaveChangesAsync();
    }

    [RelayCommand]
    private async Task SalvarConfiguracaoAsync()
    {
        try { await SalvarAsync(); ShowNotification("Concluído", "Configurações salvas para este cursilho."); }
        catch (Exception ex) { ShowNotification("Erro", ex.Message); }
    }

    [RelayCommand]
    private async Task ImprimeCrachasAsync()
    {
        try
        {
            await SalvarAsync();
            byte[] pdf;
            if (ImprimeResponsaveis)
            {
                var responsaveis = await LoadResponsaveisDoBancoAsync();
                if (responsaveis.Count == 0) throw new InvalidOperationException("Nenhum responsável encontrado para o cursilho selecionado.");
                pdf = PdfService.GerarCrachasResponsaveisPersonalizados(responsaveis, Configuracao);
            }
            else
            {
                var candidatos = await LoadCandidatosDoBancoAsync();
                if (candidatos.Count == 0) throw new InvalidOperationException("Nenhum cursilhista encontrado para o cursilho selecionado.");
                pdf = PdfService.GerarCrachasPersonalizados(candidatos, Configuracao);
            }
            await ExportService.ExportAndOpenAsync(pdf, $"Crachas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            ShowNotification("Concluído", "Crachás gerados. As configurações foram salvas.");
        }
        catch (Exception ex) { ShowNotification("Erro", $"Não foi possível gerar os crachás: {ex.Message}"); }
    }

    [RelayCommand]
    private async Task ImprimeCapasAsync()
    {
        try
        {
            await SalvarAsync();
            var cursilho = MainWindowViewModel.Config.CursilhoPadrao ?? throw new InvalidOperationException("Selecione um cursilho.");
            var responsaveis = (await LoadResponsaveisDoBancoAsync()).Where(r => r.Equipe == Equipe.Vanguarda).ToList();
            if (responsaveis.Count == 0) throw new InvalidOperationException("Nenhum responsável da Vanguarda encontrado para este cursilho.");
            var pdf = PdfService.GerarCapasResponsaveis(cursilho, responsaveis, Configuracao);
            await ExportService.ExportAndOpenAsync(pdf, $"Capas_Responsaveis_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            ShowNotification("Concluído", "Capas dos responsáveis geradas. As configurações foram salvas.");
        }
        catch (Exception ex) { ShowNotification("Erro", $"Não foi possível gerar as capas: {ex.Message}"); }
    }
}
